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

    const map = L.map('hazardPickerMap', { zoomControl: false }).setView([startLat, startLng], 16);
    L.control.zoom({ position: 'topright' }).addTo(map);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    function createRedPinIcon() {
        const svg = `
            <svg xmlns="http://www.w3.org/2000/svg" width="30" height="38" viewBox="0 0 30 38" style="filter:drop-shadow(0 4px 6px rgba(0,0,0,0.24));">
                <path d="M15 2C8.37 2 3 7.37 3 14c0 8.5 10.6 20.6 11.45 21.55a.75.75 0 0 0 1.1 0C16.4 34.6 27 22.5 27 14 27 7.37 21.63 2 15 2z"
                      fill="#E61E3C" stroke="#FFFFFF" stroke-width="2" />
                <circle cx="15" cy="13.5" r="4.5" fill="#FFFFFF" />
            </svg>`;
        return L.divIcon({
            className: 'ka-pin-divicon',
            html: svg,
            iconSize: [30, 38],
            iconAnchor: [15, 36]
        });
    }

    let marker = null;

    function setMarker(lat, lng) {
        const roundedLat = lat.toFixed(6);
        const roundedLng = lng.toFixed(6);

        latInput.value = roundedLat;
        lngInput.value = roundedLng;
        latInput.dispatchEvent(new Event('change', { bubbles: true }));
        lngInput.dispatchEvent(new Event('change', { bubbles: true }));

        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng], {
                draggable: true,
                icon: createRedPinIcon()
            }).addTo(map);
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
