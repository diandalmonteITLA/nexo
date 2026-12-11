(() => {
    for (const field of document.querySelectorAll("[data-character-count]")) {
        const counter = document.getElementById(field.dataset.characterCount);
        const updateCount = () => {
            counter.textContent = `${field.value.length} de ${field.maxLength} caracteres`;
        };
        field.addEventListener("input", updateCount);
        updateCount();
    }

    for (const input of document.querySelectorAll("[data-photo-preview]")) {
        const preview = document.getElementById(input.dataset.photoPreview);
        const error = document.getElementById(input.dataset.photoError);
        const maxPhotos = Number(input.dataset.photoLimit);
        const maxBytes = 5 * 1024 * 1024;
        const previewUrls = [];

        function renderPhotos() {
            for (const url of previewUrls.splice(0)) {
                URL.revokeObjectURL(url);
            }
            preview.replaceChildren();

            const files = Array.from(input.files);
            let message = "";
            if (files.length > maxPhotos) {
                message = `Selecciona hasta ${maxPhotos} fotos y vuelve a intentarlo.`;
            } else if (files.some(file => file.size > maxBytes)) {
                message = "Cada foto debe pesar 5 MB o menos. Quita las que superen ese tamaño.";
            }

            error.textContent = message;
            error.hidden = message === "";
            if (files.length > maxPhotos) {
                return;
            }

            files.forEach((file, index) => {
                const card = document.createElement("div");
                card.className = "nexo-photo-preview";
                if (file.type.startsWith("image/") && file.size <= maxBytes) {
                    const image = document.createElement("img");
                    image.alt = file.name;
                    image.src = URL.createObjectURL(file);
                    previewUrls.push(image.src);
                    card.append(image);
                } else {
                    const name = document.createElement("p");
                    name.className = "nexo-subtle";
                    name.textContent = file.name;
                    card.append(name);
                }

                const remove = document.createElement("button");
                remove.type = "button";
                remove.className = "nexo-button nexo-button-secondary";
                remove.textContent = "Quitar";
                remove.setAttribute("aria-label", `Quitar ${file.name}`);
                remove.addEventListener("click", () => {
                    const remaining = new DataTransfer();
                    files.filter((_, position) => position !== index).forEach(photo => remaining.items.add(photo));
                    input.files = remaining.files;
                    renderPhotos();
                    input.focus();
                });

                card.append(remove);
                preview.append(card);
            });
        }

        input.addEventListener("change", renderPhotos);
        input.form.addEventListener("submit", event => {
            if (!error.hidden) {
                event.preventDefault();
                input.focus();
            }
        }, true);
    }
})();
