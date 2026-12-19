const severityColors = {
    Critical: "#E61E3C",
    High: "#F59E1D",
    Medium: "#13344D",
    Low: "#229ED9"
};

function formatEnumLabel(val) {
    if (!val) return "Unknown Hazard";
    return String(val).replace(/([a-z])([A-Z])/g, "$1 $2");
}

function createPinIcon(color, isUnverified) {
    const dashAttr = isUnverified ? 'stroke-dasharray="3 2"' : "";
    const opacity = isUnverified ? "0.82" : "1";
    const svg = `
        <svg xmlns="http://www.w3.org/2000/svg" width="30" height="38" viewBox="0 0 30 38" style="opacity:${opacity};filter:drop-shadow(0 4px 6px rgba(0,0,0,0.24));">
            <path d="M15 2C8.37 2 3 7.37 3 14c0 8.5 10.6 20.6 11.45 21.55a.75.75 0 0 0 1.1 0C16.4 34.6 27 22.5 27 14 27 7.37 21.63 2 15 2z"
                  fill="${color}" stroke="#FFFFFF" stroke-width="2" ${dashAttr} />
            <circle cx="15" cy="13.5" r="4.5" fill="#FFFFFF" />
        </svg>`;
    return L.divIcon({
        className: "ka-pin-divicon",
        html: svg,
        iconSize: [30, 38],
        iconAnchor: [15, 36],
        popupAnchor: [0, -34]
    });
}

const mapEl = document.getElementById("hazard-map");
const isAuthenticated = mapEl?.dataset?.isAuth === "true";

const map = L.map("hazard-map", {
    minZoom: 3,
    zoomControl: false,
    maxBounds: [[-85, -180], [85, 180]],
    maxBoundsViscosity: 1.0
}).setView([14.5979, 121.0108], 16);

L.control.zoom({ position: "topright" }).addTo(map);

L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 19,
    noWrap: true,
    attribution: "&copy; OpenStreetMap contributors"
}).addTo(map);

function getStatusLine(pin) {
    const status = pin.status || "Reported";
    if (pin.dueAt && (status === "Verified" || status === "Forwarded")) {
        const diffMs = new Date(pin.dueAt).getTime() - Date.now();
        if (diffMs < 0) {
            const days = Math.max(1, Math.floor(Math.abs(diffMs) / (1000 * 60 * 60 * 24)));
            return `${status} · ${days} day${days === 1 ? "" : "s"} past repair target`;
        }
        const daysLeft = Math.max(1, Math.ceil(diffMs / (1000 * 60 * 60 * 24)));
        return `${status} · ${daysLeft} day${daysLeft === 1 ? "" : "s"} until repair target`;
    }
    return status;
}

function isPinOverdue(pin) {
    if (!pin.dueAt) return false;
    if (pin.status !== "Verified" && pin.status !== "Forwarded") return false;
    return new Date(pin.dueAt).getTime() < Date.now();
}

function buildPopup(pin) {
    const card = document.createElement("div");
    card.className = "ka-popup-card";

    const top = document.createElement("div");
    top.className = "ka-popup-top";

    const photoSlot = document.createElement("div");
    photoSlot.className = "ka-popup-thumb-wrap";
    if (pin.photoPath) {
        const img = document.createElement("img");
        img.src = pin.photoPath;
        img.alt = formatEnumLabel(pin.hazardType);
        img.className = "ka-popup-thumb";
        img.onerror = () => {
            photoSlot.innerHTML = '<span class="ka-popup-thumb-fallback">Hazard<br/>Photo</span>';
        };
        photoSlot.appendChild(img);
    } else {
        photoSlot.innerHTML = '<span class="ka-popup-thumb-fallback">Hazard<br/>Photo</span>';
    }
    top.appendChild(photoSlot);

    const head = document.createElement("div");
    head.className = "ka-popup-head";

    const title = document.createElement("div");
    title.className = "ka-popup-title";
    title.textContent = formatEnumLabel(pin.hazardType);
    head.appendChild(title);

    const descText = pin.description || pin.locationNote || "Reported community road hazard.";
    const desc = document.createElement("div");
    desc.className = "ka-popup-desc";
    desc.textContent = descText.length > 72 ? `${descText.slice(0, 72)}…` : descText;
    head.appendChild(desc);

    const pill = document.createElement("span");
    pill.className = "ka-popup-sev-pill";
    const statusTag = isPinOverdue(pin) ? "OVERDUE" : (pin.status || "REPORTED").toUpperCase();
    pill.textContent = `${(pin.severity || "UNKNOWN").toUpperCase()} · ${statusTag}`;
    head.appendChild(pill);

    top.appendChild(head);
    card.appendChild(top);

    const bullets = document.createElement("div");
    bullets.className = "ka-popup-bullets";

    if (pin.locationNote) {
        const locLine = document.createElement("div");
        locLine.className = "ka-popup-bullet-row";
        locLine.innerHTML = '<span class="ka-popup-bdot"></span>';
        const locTxt = document.createElement("span");
        locTxt.textContent = pin.locationNote;
        locLine.appendChild(locTxt);
        bullets.appendChild(locLine);
    }

    const stLine = document.createElement("div");
    stLine.className = "ka-popup-bullet-row";
    stLine.innerHTML = '<span class="ka-popup-bdot"></span>';
    const stTxt = document.createElement("span");
    stTxt.textContent = getStatusLine(pin);
    stLine.appendChild(stTxt);
    bullets.appendChild(stLine);

    card.appendChild(bullets);

    const footer = document.createElement("div");
    footer.className = "ka-popup-footer";

    const actions = document.createElement("div");
    actions.className = "ka-popup-actions";

    if (pin.id != null) {
        if (isAuthenticated) {
            const confirmLink = document.createElement("a");
            confirmLink.href = `/Hazards/Details/${encodeURIComponent(pin.id)}`;
            confirmLink.className = "ka-popup-text-link";
            confirmLink.textContent = "Confirm";
            actions.appendChild(confirmLink);
        }

        const detailsLink = document.createElement("a");
        detailsLink.href = `/Hazards/Details/${encodeURIComponent(pin.id)}`;
        detailsLink.className = "ka-popup-text-link";
        detailsLink.textContent = "View Details";
        actions.appendChild(detailsLink);
    }

    footer.appendChild(actions);

    const badge = document.createElement("span");
    badge.className = "ka-popup-count-badge";
    const confirms = Number.isFinite(Number(pin.confirmationCount)) ? Number(pin.confirmationCount) : 0;
    badge.textContent = `${confirms}/3`;
    footer.appendChild(badge);

    card.appendChild(footer);
    return card;
}

const markersLayer = L.layerGroup().addTo(map);
const toggleVerified = document.getElementById("toggleVerifiedPins");
const toggleUnverified = document.getElementById("toggleUnverifiedPins");

async function loadPins() {
    const showVerified = toggleVerified ? toggleVerified.checked : true;
    const showUnverified = toggleUnverified ? toggleUnverified.checked : false;

    if (!showVerified && !showUnverified) {
        markersLayer.clearLayers();
        return;
    }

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
            const isUnverified = pin.status === "Reported";
            if (isUnverified && !showUnverified) return;
            if (!isUnverified && !showVerified) return;

            const lat = Number(pin.latitude);
            const lng = Number(pin.longitude);

            if (!Number.isFinite(lat) || !Number.isFinite(lng)) {
                return;
            }

            const color = pin.status === "Repaired"
                ? "#6BBF3B"
                : (severityColors[pin.severity] || "#64748b");

            L.marker([lat, lng], {
                icon: createPinIcon(color, isUnverified)
            })
                .bindPopup(buildPopup(pin), { className: "ka-leaflet-popup", maxWidth: 330 })
                .addTo(markersLayer);
        });
    } catch (err) {
        console.error(err);
    }
}

loadPins();
if (toggleVerified) {
    toggleVerified.addEventListener("change", loadPins);
}
if (toggleUnverified) {
    toggleUnverified.addEventListener("change", loadPins);
}
