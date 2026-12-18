using System.Text;
using KalsadaAlert.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

namespace KalsadaAlert.Tests
{
    [TestFixture]
    public class FileUploadServiceTests
    {
        private string _tempWebRoot = string.Empty;
        private FileUploadService _service = null!;

        private static readonly byte[] MinimalPngBytes =
        [
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
            0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53,
            0xDE, 0x00, 0x00, 0x00, 0x0C, 0x49, 0x44, 0x41, 0x54, 0x08, 0xD7, 0x63, 0xF8, 0xCF, 0xC0, 0x00,
            0x00, 0x03, 0x01, 0x01, 0x00, 0x18, 0xDD, 0x8D, 0xB0, 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E,
            0x44, 0xAE, 0x42, 0x60, 0x82
        ];

        [SetUp]
        public void SetUp()
        {
            _tempWebRoot = Path.Combine(Path.GetTempPath(), "KalsadaAlertTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempWebRoot);
            _service = new FileUploadService(new FakeWebHostEnvironment(_tempWebRoot));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempWebRoot))
                Directory.Delete(_tempWebRoot, recursive: true);
        }

        [Test]
        public async Task SavePhotoAsync_NullOrEmptyFile_ReturnsFailure()
        {
            // Arrange
            await using var emptyStream = new MemoryStream();
            var emptyFile = new FormFile(emptyStream, 0, 0, "Photo", "empty.png");

            // Act
            var nullResult = await _service.SavePhotoAsync(null);
            var emptyResult = await _service.SavePhotoAsync(emptyFile);

            // Assert
            Assert.That(nullResult.Success, Is.False);
            Assert.That(nullResult.PhotoPath, Is.Null);
            Assert.That(nullResult.ErrorMessage, Is.Not.Empty);

            Assert.That(emptyResult.Success, Is.False);
            Assert.That(emptyResult.PhotoPath, Is.Null);
            Assert.That(emptyResult.ErrorMessage, Is.Not.Empty);
        }

        [Test]
        public async Task SavePhotoAsync_ExceedsFiveMegabytes_ReturnsFailure()
        {
            // Arrange
            const long oversizedLength = (5 * 1024 * 1024) + 1;
            await using var stream = new MemoryStream([0xFF, 0xD8, 0xFF]);
            var file = new FormFile(stream, 0, oversizedLength, "Photo", "huge.jpg");

            // Act
            var result = await _service.SavePhotoAsync(file);

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("5 MB"));
        }

        [Test]
        public async Task SavePhotoAsync_DisallowedExtension_ReturnsFailure()
        {
            // Arrange
            await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("not allowed"));
            var file = new FormFile(stream, 0, stream.Length, "Photo", "payload.exe");

            // Act
            var result = await _service.SavePhotoAsync(file);

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Only .jpg, .jpeg, .png, and .webp"));
        }

        [Test]
        public async Task SavePhotoAsync_SpoofedJpgWithPlainTextBytes_ReturnsFailure()
        {
            // Arrange
            await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("This is actually plain text"));
            var file = new FormFile(stream, 0, stream.Length, "Photo", "fake.jpg");

            // Act
            var result = await _service.SavePhotoAsync(file);

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("not a valid image"));
        }

        [Test]
        public async Task SavePhotoAsync_ValidPng_SavesWithGuidFilenameUnderUploads()
        {
            // Arrange
            await using var stream = new MemoryStream(MinimalPngBytes);
            var file = new FormFile(stream, 0, MinimalPngBytes.Length, "Photo", "hazard.png");

            // Act
            var result = await _service.SavePhotoAsync(file);

            // Assert
            Assert.That(result.Success, Is.True);
            Assert.That(result.PhotoPath, Does.StartWith("/uploads/").And.EndWith(".png"));
            Assert.That(result.PhotoPath, Does.Not.Contain("hazard.png"));

            var savedFileName = Path.GetFileName(result.PhotoPath!);
            var savedFullPath = Path.Combine(_tempWebRoot, "uploads", savedFileName);
            Assert.That(File.Exists(savedFullPath), Is.True);
        }

        [Test]
        public async Task DeletePhoto_ExistingUploadedFile_DeletesFromDisk()
        {
            // Arrange
            await using var stream = new MemoryStream(MinimalPngBytes);
            var file = new FormFile(stream, 0, MinimalPngBytes.Length, "Photo", "todelete.png");
            var saved = await _service.SavePhotoAsync(file);
            var fullPath = Path.Combine(_tempWebRoot, "uploads", Path.GetFileName(saved.PhotoPath!));

            // Act
            _service.DeletePhoto(saved.PhotoPath);

            // Assert
            Assert.That(File.Exists(fullPath), Is.False);
        }

        private sealed class FakeWebHostEnvironment(string webRootPath) : IWebHostEnvironment
        {
            public string WebRootPath { get; set; } = webRootPath;
            public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
            public string ApplicationName { get; set; } = "KalsadaAlert";
            public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
            public string ContentRootPath { get; set; } = webRootPath;
            public string EnvironmentName { get; set; } = "Testing";
        }
    }
}
