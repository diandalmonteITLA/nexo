(() => {
    const form = document.getElementById("register-form");
    const submitButton = form.querySelector('button[type="submit"]');
    const idleLabel = submitButton.textContent;

    document.addEventListener("submit", event => {
        if (event.target !== form || event.defaultPrevented) {
            return;
        }

        if (submitButton.disabled) {
            event.preventDefault();
            return;
        }

        submitButton.disabled = true;
        submitButton.textContent = "Creando cuenta…";
    });

    window.addEventListener("pageshow", () => {
        submitButton.disabled = false;
        submitButton.textContent = idleLabel;
    });
})();
