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

    const map = L.map('alertPickerMap').setView([defaultLat, defaultLng], 15);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    const existingDataEl = document.getElementById('existingPinsData');
    if (existingDataEl) {
        try {
            const savedPins = JSON.parse(existingDataEl.textContent || '[]');
            savedPins.forEach(pin => {
                L.circle([pin.latitude, pin.longitude], {
                    radius: pin.radiusMeters,
                    color: '#0d6efd',
                    fillColor: '#0d6efd',
                    fillOpacity: 0.12,
                    weight: 1.5
                }).bindPopup(`<strong>${pin.label}</strong><br>${pin.radiusMeters} m radius`).addTo(map);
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

    function setAlertCenter(lat, lng) {
        if (!latInput || !lngInput) {
            return;
        }

        const radius = getRadius();
        latInput.value = lat.toFixed(6);
        lngInput.value = lng.toFixed(6);

        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng], { draggable: true }).addTo(map);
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
                color: '#dc3545',
                fillColor: '#dc3545',
                fillOpacity: 0.2,
                weight: 2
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
        radiusSlider.addEventListener('input', function () {
            const radius = getRadius();
            radiusLabel.textContent = `${radius} m`;
            if (previewCircle) {
                previewCircle.setRadius(radius);
            }
        });
    }
});