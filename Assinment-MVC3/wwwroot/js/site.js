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

    document.querySelectorAll("[data-filter-search]").forEach((input) => {
        const list = document.querySelector(input.getAttribute("data-filter-search") || "");
        if (!list) {
            return;
        }

        input.addEventListener("input", () => {
            const query = input.value.trim().toLowerCase();
            list.querySelectorAll("[data-search]").forEach((item) => {
                const haystack = (item.getAttribute("data-search") || "").toLowerCase();
                item.hidden = !haystack.includes(query);
            });
        });
    });

    document.querySelectorAll("[data-session-search]").forEach((input) => {
        const list = document.querySelector(input.getAttribute("data-session-search") || "");
        const pills = document.querySelector("[data-status-pills]");
        if (!list) {
            return;
        }

        const apply = () => {
            const query = input.value.trim().toLowerCase();
            const status = pills?.querySelector(".pill.on")?.getAttribute("data-status") || "all";
            list.querySelectorAll("[data-session]").forEach((item) => {
                const haystack = (item.getAttribute("data-search") || "").toLowerCase();
                const statusOk = status === "all" || item.getAttribute("data-status") === status;
                item.hidden = !(statusOk && haystack.includes(query));
            });
        };

        input.addEventListener("input", apply);
        pills?.querySelectorAll(".pill").forEach((pill) => {
            pill.addEventListener("click", () => {
                pills.querySelectorAll(".pill").forEach((item) => item.classList.remove("on"));
                pill.classList.add("on");
                apply();
            });
        });
    });
})();
