(() => {
    const app = document.querySelector(".app");

    document.querySelectorAll("[data-nav-toggle]").forEach((element) => {
        element.addEventListener("click", () => app?.classList.toggle("nav-open"));
    });

    document.querySelectorAll(".toast-r button").forEach((button) => {
        button.addEventListener("click", () => button.closest(".toast-r")?.remove());
    });

    document.querySelectorAll("form[data-confirm]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            const message = form.getAttribute("data-confirm");
            if (message && !window.confirm(message)) {
                event.preventDefault();
            }
        });
    });
})();
