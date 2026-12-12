document.addEventListener('DOMContentLoaded', function () {
    const mapElement = document.getElementById('hazardPickerMap');
    const latInput = document.getElementById('Latitude');
    const lngInput = document.getElementById('Longitude');

    if (!mapElement || !latInput || !lngInput) {
        return;
    }

    const defaultLat = 14.5979;
    const defaultLng = 121.0108;

    const existingLat = parseFloat(latInput.value);
    const existingLng = parseFloat(lngInput.value);
    const hasExistingCoords = !isNaN(existingLat) && !isNaN(existingLng);

    const startLat = hasExistingCoords ? existingLat : defaultLat;
    const startLng = hasExistingCoords ? existingLng : defaultLng;

    const map = L.map('hazardPickerMap').setView([startLat, startLng], 16);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    let marker = null;

    function setMarker(lat, lng) {
        const roundedLat = lat.toFixed(6);
        const roundedLng = lng.toFixed(6);

        latInput.value = roundedLat;
        lngInput.value = roundedLng;

        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng], { draggable: true }).addTo(map);
            marker.on('dragend', function (e) {
                const pos = e.target.getLatLng();
                latInput.value = pos.lat.toFixed(6);
                lngInput.value = pos.lng.toFixed(6);
            });
        }
    }

    if (hasExistingCoords) {
        setMarker(existingLat, existingLng);
    }

    map.on('click', function (e) {
        setMarker(e.latlng.lat, e.latlng.lng);
    });
});