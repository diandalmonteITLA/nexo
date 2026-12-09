(() => {
    function getApproximatePosition() {
        return new Promise((resolve, reject) => {
            navigator.geolocation.getCurrentPosition(({ coords }) => {
                resolve({
                    latitude: Number(coords.latitude.toFixed(2)),
                    longitude: Number(coords.longitude.toFixed(2))
                });
            }, reject, { timeout: 10000, maximumAge: 60000 });
        });
    }

    function initializeClientDistances(panel) {
        if (!navigator.geolocation || !window.isSecureContext) {
            return;
        }

        const cells = Array.from(document.querySelectorAll('[data-distance-profile]:not([data-distance-profile=""])'));
        const button = panel.querySelector("#calculate-distances");
        const status = panel.querySelector("#distance-status");
        const token = panel.querySelector('input[name="__RequestVerificationToken"]').value;
        const profileIds = cells.map(cell => Number(cell.dataset.distanceProfile));
        const numberFormat = new Intl.NumberFormat("es-DO", { maximumFractionDigits: 1 });

        for (const cell of cells) {
            cell.textContent = "Por calcular";
        }

        panel.hidden = false;
        button.addEventListener("click", async () => {
            button.disabled = true;
            status.textContent = "Calculando distancias…";

            try {
                const position = await getApproximatePosition();
                const response = await fetch(panel.dataset.url, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken": token
                    },
                    body: JSON.stringify({ ...position, profileIds })
                });

                if (!response.ok) {
                    throw new Error("Distance request failed.");
                }

                const distances = await response.json();
                for (const cell of cells) {
                    const distance = distances[cell.dataset.distanceProfile];
                    if (distance === undefined) {
                        cell.textContent = "No disponible";
                    } else {
                        cell.textContent = distance < 1 ? "Menos de 1 km" : numberFormat.format(distance) + " km";
                    }
                }

                status.textContent = Object.keys(distances).length > 0
                    ? "Distancias estimadas en línea recta."
                    : "La ubicación de estos profesionales no está disponible.";
            } catch (error) {
                status.textContent = error.code === 1
                    ? "Permite el acceso a tu ubicación para calcular las distancias."
                    : "No se pudieron calcular las distancias. Intenta de nuevo.";
            } finally {
                button.disabled = false;
            }
        });
    }

    function initializeProfileLocation(panel) {
        const latitude = panel.querySelector("#ApproximateLatitude");
        const longitude = panel.querySelector("#ApproximateLongitude");
        const controls = panel.querySelector("#profile-location-controls");
        const useButton = panel.querySelector("#use-profile-location");
        const clearButton = panel.querySelector("#clear-profile-location");
        const status = panel.querySelector("#profile-location-status");
        const canLocate = Boolean(navigator.geolocation && window.isSecureContext);

        controls.hidden = false;
        useButton.disabled = !canLocate;
        clearButton.disabled = !latitude.value || !longitude.value;
        status.textContent = clearButton.disabled
            ? "Ubicación aproximada sin configurar."
            : "Ubicación aproximada guardada.";

        useButton.addEventListener("click", async () => {
            useButton.disabled = true;
            clearButton.disabled = true;
            status.textContent = "Obteniendo ubicación…";
            try {
                const position = await getApproximatePosition();
                latitude.value = position.latitude;
                longitude.value = position.longitude;
                status.textContent = "Guarda el perfil para actualizar la ubicación aproximada.";
            } catch {
                status.textContent = "No se pudo obtener la ubicación. Comprueba los permisos e intenta de nuevo.";
            } finally {
                useButton.disabled = false;
                clearButton.disabled = !latitude.value || !longitude.value;
            }
        });

        clearButton.addEventListener("click", () => {
            latitude.value = "";
            longitude.value = "";
            clearButton.disabled = true;
            status.textContent = "Guarda el perfil para quitar la ubicación aproximada.";
        });
    }

    const clientPanel = document.getElementById("client-distances");
    if (clientPanel) {
        initializeClientDistances(clientPanel);
    }

    const profilePanel = document.getElementById("professional-location");
    if (profilePanel) {
        initializeProfileLocation(profilePanel);
    }
})();
