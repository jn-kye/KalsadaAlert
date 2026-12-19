document.addEventListener('DOMContentLoaded', function () {
    const mapEl = document.getElementById('alertPickerMap');
    if (!mapEl) {
        return;
    }

    const latInput = document.getElementById('NewPin_Latitude');
    const lngInput = document.getElementById('NewPin_Longitude');
    const radiusSlider = document.getElementById('NewPin_RadiusMeters');
    const radiusLabel = document.getElementById('radiusDisplay');

    const defaultLat = 14.5979;
    const defaultLng = 121.0108;

    const map = L.map('alertPickerMap', { zoomControl: false }).setView([defaultLat, defaultLng], 15);
    L.control.zoom({ position: 'topright' }).addTo(map);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    function createRedDotIcon() {
        return L.divIcon({
            className: 'ka-pin-divicon',
            html: '<div class="ka-alert-center-dot"></div>',
            iconSize: [14, 14],
            iconAnchor: [7, 7]
        });
    }

    const existingDataEl = document.getElementById('existingPinsData');
    if (existingDataEl) {
        try {
            const savedPins = JSON.parse(existingDataEl.textContent || '[]');
            savedPins.forEach(pin => {
                L.circle([pin.latitude, pin.longitude], {
                    radius: pin.radiusMeters,
                    color: '#E61E3C',
                    fillColor: '#E61E3C',
                    fillOpacity: 0.12,
                    weight: 1.5
                }).bindPopup(`<strong>${pin.label}</strong><br>${pin.radiusMeters} m radius`).addTo(map);

                L.marker([pin.latitude, pin.longitude], {
                    icon: createRedDotIcon(),
                    interactive: false
                }).addTo(map);
            });
        } catch (e) {
            console.error('Could not parse saved alert pins:', e);
        }
    }

    let marker = null;
    let previewCircle = null;

    function getRadius() {
        return radiusSlider ? (parseInt(radiusSlider.value, 10) || 500) : 500;
    }

    function updateSliderTrack() {
        if (!radiusSlider) return;
        const min = parseFloat(radiusSlider.min) || 100;
        const max = parseFloat(radiusSlider.max) || 1000;
        const val = parseFloat(radiusSlider.value) || 500;
        const pct = ((val - min) / (max - min)) * 100;
        radiusSlider.style.background = `linear-gradient(to right, #E61E3C 0%, #E61E3C ${pct}%, #E5E7EB ${pct}%, #E5E7EB 100%)`;
    }

    function setAlertCenter(lat, lng) {
        if (!latInput || !lngInput) {
            return;
        }

        const radius = getRadius();
        latInput.value = lat.toFixed(6);
        lngInput.value = lng.toFixed(6);
        latInput.dispatchEvent(new Event('change', { bubbles: true }));
        lngInput.dispatchEvent(new Event('change', { bubbles: true }));

        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng], {
                draggable: true,
                icon: createRedDotIcon()
            }).addTo(map);
            marker.on('dragend', function (e) {
                const pos = e.target.getLatLng();
                setAlertCenter(pos.lat, pos.lng);
            });
        }

        if (previewCircle) {
            previewCircle.setLatLng([lat, lng]);
            previewCircle.setRadius(radius);
        } else {
            previewCircle = L.circle([lat, lng], {
                radius: radius,
                color: '#E61E3C',
                fillColor: '#E61E3C',
                fillOpacity: 0.16,
                weight: 1.5
            }).addTo(map);
        }
    }

    if (latInput && lngInput) {
        const existingLat = parseFloat(latInput.value);
        const existingLng = parseFloat(lngInput.value);
        if (!isNaN(existingLat) && !isNaN(existingLng)) {
            setAlertCenter(existingLat, existingLng);
            map.setView([existingLat, existingLng], 15);
        }

        map.on('click', function (e) {
            setAlertCenter(e.latlng.lat, e.latlng.lng);
        });
    }

    if (radiusSlider && radiusLabel) {
        radiusLabel.textContent = `${getRadius()} m`;
        updateSliderTrack();
        radiusSlider.addEventListener('input', function () {
            const radius = getRadius();
            radiusLabel.textContent = `${radius} m`;
            updateSliderTrack();
            if (previewCircle) {
                previewCircle.setRadius(radius);
            }
        });
    }
});
