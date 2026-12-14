const severityColors = {
    Critical: "#dc2626",
    High: "#ea580c",
    Medium: "#eab308",
    Low: "#2563eb"
};

const map = L.map("hazard-map", {
    minZoom: 3,
    maxBounds: [[-85, -180], [85, 180]],
    maxBoundsViscosity: 1.0
}).setView([14.5979, 121.0108], 16);

L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 19,
    noWrap: true,
    attribution: "&copy; OpenStreetMap contributors"
}).addTo(map);

function buildPopup(pin) {
    const box = document.createElement("div");

    if (pin.photoPath) {
        const img = document.createElement("img");
        img.src = pin.photoPath;
        img.alt = pin.hazardType || "Hazard photo";
        img.className = "map-popup-img mb-2";
        img.onerror = () => img.remove();
        box.appendChild(img);
    }

    const title = document.createElement("div");
    title.className = "fw-bold";
    title.textContent = pin.hazardType || "Unknown Hazard";
    box.appendChild(title);

    const meta = document.createElement("div");
    meta.className = "small text-muted mb-2";
    meta.textContent = `${pin.severity || "Unknown"} • ${pin.status || "Reported"}`;
    box.appendChild(meta);

    if (pin.id != null) {
        const link = document.createElement("a");
        link.href = `/Hazards/Details/${encodeURIComponent(pin.id)}`;
        link.textContent = "View Details";
        box.appendChild(link);
    }

    return box;
}

const markersLayer = L.layerGroup().addTo(map);
const toggleUnverified = document.getElementById("toggleUnverifiedPins");

async function loadPins(showUnverified = false) {
    try {
        const url = `/Home/MapPins?showUnverified=${encodeURIComponent(Boolean(showUnverified))}`;
        const res = await fetch(url, { headers: { "Accept": "application/json" } });

        if (!res.ok) {
            throw new Error(`Failed to load map pins (${res.status})`);
        }

        const pins = await res.json();
        markersLayer.clearLayers();

        if (!Array.isArray(pins)) {
            return;
        }

        pins.forEach(pin => {
            const lat = Number(pin.latitude);
            const lng = Number(pin.longitude);

            if (!Number.isFinite(lat) || !Number.isFinite(lng)) {
                return;
            }

            const color = severityColors[pin.severity] || "#64748b";
            const isUnverified = pin.status === "Reported";

            L.circleMarker([lat, lng], {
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
    } catch (err) {
        console.error(err);
    }
}

if (toggleUnverified) {
    loadPins(toggleUnverified.checked);
    toggleUnverified.addEventListener("change", function () {
        loadPins(this.checked);
    });
} else {
    loadPins(false);
}