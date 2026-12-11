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

fetch("/Home/MapPins")
    .then(res => res.json())
    .then(pins => {
        pins.forEach(pin => {
            const color = severityColors[pin.severity] || "#64748b";
            L.circleMarker([pin.latitude, pin.longitude], {
                radius: 9,
                color: "#ffffff",
                weight: 2,
                fillColor: color,
                fillOpacity: 0.9
            })
            .bindPopup(buildPopup(pin))
            .addTo(map);
        });
    });
