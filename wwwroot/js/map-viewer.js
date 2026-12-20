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

L.control.zoom({
    position: "bottomright",
    zoomInText: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"><line x1="12" y1="5" x2="12" y2="19" /><line x1="5" y1="12" x2="19" y2="12" /></svg>',
    zoomOutText: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round"><line x1="5" y1="12" x2="19" y2="12" /></svg>'
}).addTo(map);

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

function getSeverityBadgeClass(severity) {
    switch (severity) {
        case "Critical": return "badge-severity-critical";
        case "High": return "badge-severity-high";
        case "Medium": return "badge-severity-medium";
        default: return "badge-severity-low";
    }
}

function buildPopup(pin) {
    const card = document.createElement("div");
    card.className = "ka-popup-card";

    const photoWrap = document.createElement("div");
    photoWrap.className = "ka-popup-banner";
    if (pin.photoPath) {
        const img = document.createElement("img");
        img.src = pin.photoPath;
        img.alt = formatEnumLabel(pin.hazardType);
        img.className = "ka-popup-banner-img";
        img.onerror = () => {
            img.remove();
            const fb = document.createElement("span");
            fb.className = "ka-popup-thumb-fallback";
            fb.textContent = "Hazard Photo";
            photoWrap.appendChild(fb);
        };
        photoWrap.appendChild(img);
    } else {
        const fb = document.createElement("span");
        fb.className = "ka-popup-thumb-fallback";
        fb.textContent = "Hazard Photo";
        photoWrap.appendChild(fb);
    }

    const sevBadge = document.createElement("span");
    sevBadge.className = `badge ka-popup-sev-badge ${getSeverityBadgeClass(pin.severity)}`;
    sevBadge.textContent = pin.severity || "Unknown";
    photoWrap.appendChild(sevBadge);

    card.appendChild(photoWrap);

    const body = document.createElement("div");
    body.className = "ka-popup-body";

    const title = document.createElement("div");
    title.className = "ka-popup-title";
    title.textContent = formatEnumLabel(pin.hazardType);
    body.appendChild(title);

    const descText = pin.locationNote || pin.description || "Reported community road hazard.";
    const desc = document.createElement("div");
    desc.className = "ka-popup-desc";
    desc.textContent = descText.length > 78 ? `${descText.slice(0, 78)}…` : descText;
    body.appendChild(desc);

    const footer = document.createElement("div");
    footer.className = "ka-popup-footer";

    if (pin.id != null) {
        if (isAuthenticated) {
            const confirmLink = document.createElement("a");
            confirmLink.href = `/Hazards/Details/${encodeURIComponent(pin.id)}`;
            confirmLink.className = "ka-btn-red flex-grow-1";
            confirmLink.style.height = "32px";
            confirmLink.style.fontSize = "12px";
            confirmLink.textContent = "Confirm";
            footer.appendChild(confirmLink);
        }

        const detailsLink = document.createElement("a");
        detailsLink.href = `/Hazards/Details/${encodeURIComponent(pin.id)}`;
        detailsLink.className = "ka-btn-quiet flex-grow-1";
        detailsLink.style.height = "32px";
        detailsLink.style.padding = "0 12px";
        detailsLink.style.fontSize = "12px";
        detailsLink.textContent = "View Details";
        footer.appendChild(detailsLink);
    }

    body.appendChild(footer);
    card.appendChild(body);
    return card;
}

const markersLayer = L.layerGroup().addTo(map);
const mapChips = document.querySelectorAll(".ka-map-chip");
const mapSearchForm = document.getElementById("mapSearchForm");
const mapSearchInput = document.getElementById("mapSearchInput");

const activeFilters = {
    severity: null,
    status: null,
    verification: null,
    search: ""
};

function matchesMapSearch(pin, query) {
    if (!query) return true;
    const q = query.toLowerCase();
    const haystack = [
        pin.locationNote || "",
        pin.description || "",
        pin.hazardType || "",
        formatEnumLabel(pin.hazardType),
        pin.severity || "",
        pin.status || ""
    ].join(" ").toLowerCase();
    return haystack.includes(q);
}

async function loadPins(shouldFitMatches = false) {
    const wantRepaired = activeFilters.status === "Repaired";
    const wantUnverifiedOnly = activeFilters.verification === "Unverified";
    const wantVerifiedOnly = activeFilters.verification === "Verified";
    const showUnverified = wantUnverifiedOnly;

    try {
        const url = `/Home/MapPins?showUnverified=${encodeURIComponent(showUnverified)}&includeRepaired=${encodeURIComponent(wantRepaired)}`;
        const res = await fetch(url, { headers: { "Accept": "application/json" } });

        if (!res.ok) {
            throw new Error(`Failed to load map pins (${res.status})`);
        }

        const pins = await res.json();
        markersLayer.clearLayers();

        if (!Array.isArray(pins)) {
            return;
        }

        const matchedCoords = [];

        pins.forEach(pin => {
            const isUnverified = pin.status === "Reported";

            if (wantRepaired) {
                if (pin.status !== "Repaired") return;
                if (wantUnverifiedOnly) return;
            } else {
                if (wantUnverifiedOnly && !isUnverified) return;
                if (wantVerifiedOnly && isUnverified) return;
                if (!wantUnverifiedOnly && isUnverified) return;
                if (activeFilters.status === "Overdue" && !isPinOverdue(pin)) return;
            }

            if (activeFilters.severity && pin.severity !== activeFilters.severity) {
                return;
            }

            if (!matchesMapSearch(pin, activeFilters.search)) {
                return;
            }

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

            matchedCoords.push([lat, lng]);
        });

        if (shouldFitMatches && activeFilters.search && matchedCoords.length > 0) {
            if (matchedCoords.length === 1) {
                map.flyTo(matchedCoords[0], 17, { duration: 0.6 });
            } else {
                map.fitBounds(matchedCoords, { padding: [70, 70], maxZoom: 17 });
            }
        }
    } catch (err) {
        console.error(err);
    }
}

mapChips.forEach(chip => {
    chip.addEventListener("click", () => {
        const category = chip.dataset.category;
        const value = chip.dataset.value;
        if (!category || !value) return;

        activeFilters[category] = activeFilters[category] === value ? null : value;

        mapChips.forEach(btn => {
            const isSelected = activeFilters[btn.dataset.category] === btn.dataset.value;
            btn.classList.toggle("active", isSelected);
            btn.setAttribute("aria-pressed", isSelected ? "true" : "false");
        });

        loadPins(false);
    });
});

if (mapSearchForm && mapSearchInput) {
    mapSearchForm.addEventListener("submit", e => {
        e.preventDefault();
        activeFilters.search = mapSearchInput.value.trim();
        loadPins(true);
    });

    mapSearchInput.addEventListener("input", () => {
        activeFilters.search = mapSearchInput.value.trim();
        loadPins(false);
    });
}

loadPins(false);
