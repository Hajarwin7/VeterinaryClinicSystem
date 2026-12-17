
/**
 * @typedef {{ id: number | string, name: string }} Veterinarian
 */

document.addEventListener("DOMContentLoaded", function () {

    /** @type {HTMLSelectElement | null} */
    const serviceSelect = document.getElementById("ServiceId");

    /** @type {HTMLSelectElement | null} */
    const veterinarianSelect =
        document.getElementById("VeterinarianId");

    /** @type {HTMLElement | null} */
    const veterinarianContainer =
        document.getElementById("veterinarianContainer");

    /** @type {HTMLElement | null} */
    const veterinarianMessage =
        document.getElementById("veterinarianMessage");

    const form = serviceSelect?.closest("form");

    if (
        !serviceSelect ||
        !veterinarianSelect ||
        !veterinarianContainer ||
        !veterinarianMessage ||
        !form
    ) {
        return;
    }

    const veterinarianUrl = serviceSelect.dataset.veterinarianUrl;

    if (!veterinarianUrl) {
        console.error("Veterinarian URL is missing.");
        return;
    }

    let veterinariansLoaded = true;

    async function loadVeterinarians(selectedId = "") {

        const selectedOption = serviceSelect.selectedOptions[0];

        const serviceId = serviceSelect.value;

        const category = selectedOption
            ? selectedOption.dataset.category
            : "";

        veterinarianSelect.innerHTML =
            '<option value="">-- Select a Veterinarian --</option>';

        veterinarianSelect.value = "";

        if (category !== "Medical" || !serviceId || serviceId === "0") {

            veterinarianContainer.style.display = "none";
            veterinarianSelect.required = false;
            veterinarianSelect.disabled = false;
            veterinarianMessage.textContent = "";

            veterinariansLoaded = true;

            return;
        }

        veterinarianContainer.style.display = "block";
        veterinarianSelect.required = true;
        veterinarianSelect.disabled = true;

        veterinariansLoaded = false;

        veterinarianMessage.textContent =
            "Loading veterinarians...";

        try {

            const response = await fetch(
                `${veterinarianUrl}?serviceId=${encodeURIComponent(serviceId)}`
            );

            if (!response.ok) {
                throw new Error("Failed to load veterinarians.");
            }

            /** @type {Veterinarian[]} */
            const veterinarians = await response.json();

            if (!Array.isArray(veterinarians)) {
                throw new Error("Invalid veterinarian data.");
            }

            for (const veterinarian of veterinarians) {

                const option = document.createElement("option");

                option.value = String(veterinarian.id);
                option.textContent = veterinarian.name;

                veterinarianSelect.appendChild(option);
            }

            if (selectedId) {
                veterinarianSelect.value = selectedId;
            }

            veterinariansLoaded = true;

            veterinarianMessage.textContent =
                veterinarians.length === 0
                    ? "No veterinarians are available for this service."
                    : "Please select a veterinarian.";

        } catch (error) {

            console.error(error);

            veterinariansLoaded = false;

            veterinarianMessage.textContent =
                "Unable to load veterinarians. Please try again.";

        } finally {

            veterinarianSelect.disabled = false;
        }
    }

    serviceSelect.addEventListener("change", function () {
        loadVeterinarians();
    });

    form.addEventListener("submit", function (event) {

        const selectedOption = serviceSelect.selectedOptions[0];

        const category = selectedOption
            ? selectedOption.dataset.category
            : "";

        if (
            category === "Medical" &&
            (
                !veterinariansLoaded ||
                !veterinarianSelect.value
            )
        ) {
            event.preventDefault();

            veterinarianMessage.textContent =
                "Please wait for the veterinarian list to load and select a veterinarian.";
        }
    });

    loadVeterinarians(
        veterinarianSelect.dataset.selectedValue || ""
    );

});
