/* Miniri site interactions. Business workflows remain in their dedicated scripts. */
document.addEventListener("DOMContentLoaded", () => {
    // Close the mobile navigation after selecting a destination.
    const navigation = document.getElementById("mainNavigation");
    if (navigation && window.bootstrap) {
        navigation.querySelectorAll("a.nav-link:not(.dropdown-toggle)").forEach(link => {
            link.addEventListener("click", () => {
                if (window.matchMedia("(max-width: 991.98px)").matches) {
                    const collapse = bootstrap.Collapse.getInstance(navigation);
                    collapse?.hide();
                }
            });
        });
    }

    // Add a subtle loading state to submitted forms without changing their data or validation.
    document.querySelectorAll("form").forEach(form => {
        form.addEventListener("submit", event => {
            if (!form.checkValidity()) return;
            const submit = event.submitter;
            if (submit && submit.type === "submit" && !submit.dataset.noLoading) {
                submit.dataset.originalText = submit.innerHTML;
                submit.disabled = true;
                submit.classList.add("is-submitting");
                submit.setAttribute("aria-busy", "true");
            }
        });
    });
});
