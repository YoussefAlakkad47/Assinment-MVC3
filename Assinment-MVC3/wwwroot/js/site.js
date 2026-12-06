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

    document.querySelectorAll("[data-list-search]").forEach((input) => {
        const selector = input.getAttribute("data-list-search");
        if (!selector) {
            return;
        }

        const list = document.querySelector(selector);
        const count = document.querySelector(`[data-list-count="${selector}"]`);
        const noun = count?.getAttribute("data-noun") || "item";
        if (!list || !count) {
            return;
        }

        input.addEventListener("input", () => {
            const query = input.value.trim().toLowerCase();
            let visible = 0;
            list.querySelectorAll("[data-search]").forEach((item) => {
                const haystack = (item.getAttribute("data-search") || "").toLowerCase();
                const match = haystack.includes(query);
                item.hidden = !match;
                if (match) {
                    visible += 1;
                }
            });
            count.textContent = `${visible} ${visible === 1 ? noun : `${noun}s`}`;
        });
    });
})();
