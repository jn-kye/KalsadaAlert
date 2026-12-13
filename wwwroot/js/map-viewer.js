const severityColors = {
    Critical: "#dc2626",
    High: "#ea580c",
    Medium: "#eab308",
    Low: "#2563eb"
};

const map = L.map("hazard-map").setView([14.5979, 121.0108], 16);

L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 19,
    attribution: "&copy; OpenStreetMap contributors"
}).addTo(map);

function buildPopup(pin) {
    const box = document.createElement("div");

    if (pin.photoPath) {
        const img = document.createElement("img");
        img.src = pin.photoPath;
        img.alt = pin.hazardType;
        img.className = "map-popup-img mb-2";
        img.onerror = () => img.remove();
        box.appendChild(img);
    }

    const title = document.createElement("div");
    title.className = "fw-bold";
    title.textContent = pin.hazardType;
    box.appendChild(title);

    const meta = document.createElement("div");
    meta.className = "small text-muted mb-2";
    meta.textContent = `${pin.severity} • ${pin.status}`;
    box.appendChild(meta);

    const link = document.createElement("a");
    link.href = `/Hazards/Details/${pin.id}`;
    link.textContent = "View Details";
    box.appendChild(link);

    return box;
}

const markersLayer = L.layerGroup().addTo(map);
const toggleUnverified = document.getElementById("toggleUnverifiedPins");

function loadPins(showUnverified) {
    fetch(`/Home/MapPins?showUnverified=${showUnverified}`)
        .then(res => res.json())
        .then(pins => {
            markersLayer.clearLayers();
            pins.forEach(pin => {
                const color = severityColors[pin.severity] || "#64748b";
                const isUnverified = pin.status === "Reported";

                L.circleMarker([pin.latitude, pin.longitude], {
                    radius: 9,
                    color: isUnverified ? "#0f172a" : "#ffffff",
                    weight: 2,
                    dashArray: isUnverified ? "3 3" : null,
                    fillColor: color,
                    fillOpacity: isUnverified ? 0.65 : 0.9
                })
                    .bindPopup(buildPopup(pin))
                    .addTo(markersLayer);
            });
        });
}

loadPins(false);

if (toggleUnverified) {
    toggleUnverified.addEventListener("change", function () {
        loadPins(this.checked);
    });
}