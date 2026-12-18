
/**
 * @typedef {{ id: number | string, name: string }} Veterinarian
 *
 * @typedef {{
 *   veterinarianId: number | null,
 *   veterinarianName: string,
 *   availableFrom: string,
 *   lastAvailableStart: string,
 *   durationMinutes: number
 * }} AvailableAppointmentSlot
 */

document.addEventListener("DOMContentLoaded", function () {

    const serviceSelect = document.getElementById("ServiceId");

    const veterinarianSelect =
        document.getElementById("VeterinarianId");

    const veterinarianContainer =
        document.getElementById("veterinarianContainer");

    const veterinarianMessage =
        document.getElementById("veterinarianMessage");

    const appointmentDateInput =
        document.getElementById("AppointmentDate");

    const availableSlotSelect =
        document.getElementById("AvailableSlot");

    const availableSlotsMessage =
        document.getElementById("availableSlotsMessage");

    const appointmentDateTimeInput =
        document.getElementById("AppointmentDateTime");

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

    const veterinarianUrl =
        serviceSelect.dataset.veterinarianUrl;

    const availableSlotsUrl =
        serviceSelect.dataset.availableSlotsUrl;

    if (!veterinarianUrl) {
        console.error("Veterinarian URL is missing.");
        return;
    }

    let veterinariansLoaded = true;
    let slotsRequestId = 0;

    // -----------------------------
    // Veterinarian loading
    // -----------------------------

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

    // -----------------------------
    // Available appointment slots
    // -----------------------------

    function clearAvailableSlots(message) {

        if (!availableSlotSelect) return;

        availableSlotSelect.innerHTML = "";

        const option = document.createElement("option");

        option.value = "";
        option.textContent = message;

        availableSlotSelect.appendChild(option);
        availableSlotSelect.disabled = true;

        if (availableSlotsMessage) {
            availableSlotsMessage.textContent = "";
        }

        if (appointmentDateTimeInput) {
            appointmentDateTimeInput.value = "";
        }
    }

    function formatTime(date) {

        return [
            String(date.getHours()).padStart(2, "0"),
            String(date.getMinutes()).padStart(2, "0")
        ].join(":");
    }

    function roundUpToNext15Minutes(date) {

        const result = new Date(date);

        result.setSeconds(0, 0);

        const minutes = result.getMinutes();
        const roundedMinutes = Math.ceil(minutes / 15) * 15;

        result.setMinutes(roundedMinutes);

        return result;
    }

    function populateAvailableSlots(slots, category) {

        const uniqueTimes = new Map();

        for (const slot of slots) {

            const availableFrom = new Date(slot.availableFrom);
            const lastAvailableStart =
                new Date(slot.lastAvailableStart);

            let currentTime =
                roundUpToNext15Minutes(availableFrom);

            while (currentTime <= lastAvailableStart) {

                const timeValue = formatTime(currentTime);

                if (!uniqueTimes.has(timeValue)) {
                    uniqueTimes.set(timeValue, {
                        veterinarianName: slot.veterinarianName
                    });
                }

                currentTime.setMinutes(
                    currentTime.getMinutes() + 15
                );
            }
        }

        availableSlotSelect.innerHTML = "";

        const defaultOption = document.createElement("option");

        defaultOption.value = "";
        defaultOption.textContent = "-- Select an Available Time --";

        availableSlotSelect.appendChild(defaultOption);

        const sortedTimes = [...uniqueTimes.keys()].sort();

        for (const time of sortedTimes) {

            const option = document.createElement("option");

            option.value = time;

            option.textContent =
                category === "Medical"
                    ? `${time} - ${uniqueTimes.get(time).veterinarianName}`
                    : time;

            availableSlotSelect.appendChild(option);
        }

        availableSlotSelect.disabled = sortedTimes.length === 0;

        if (availableSlotsMessage) {
            availableSlotsMessage.textContent =
                sortedTimes.length === 0
                    ? "No available times for this date."
                    : "Please select an available time.";
        }
    }

    async function loadAvailableSlots() {

        if (
            !appointmentDateInput ||
            !availableSlotSelect ||
            !appointmentDateTimeInput
        ) {
            return;
        }

        const requestId = ++slotsRequestId;

        const serviceId = serviceSelect.value;
        const date = appointmentDateInput.value;

        const selectedOption = serviceSelect.selectedOptions[0];

        const category = selectedOption
            ? selectedOption.dataset.category
            : "";

        if (!availableSlotsUrl) {
            clearAvailableSlots("Availability service is unavailable.");
            return;
        }

        if (!serviceId || serviceId === "0") {
            clearAvailableSlots("-- Select a Service First --");
            return;
        }

        if (!date) {
            clearAvailableSlots("-- Select a Date First --");
            return;
        }

        if (category === "Medical" && !veterinarianSelect.value) {
            clearAvailableSlots("-- Select a Veterinarian First --");
            return;
        }

        clearAvailableSlots("Loading available times...");

        if (availableSlotsMessage) {
            availableSlotsMessage.textContent =
                "Loading available times...";
        }

        try {

            const response = await fetch(
                `${availableSlotsUrl}?serviceId=${encodeURIComponent(serviceId)}&date=${encodeURIComponent(date)}`
            );

            if (!response.ok) {
                throw new Error("Failed to load available times.");
            }

            /** @type {AvailableAppointmentSlot[]} */
            const slots = await response.json();

            if (!Array.isArray(slots)) {
                throw new Error("Invalid available slots data.");
            }

            if (requestId !== slotsRequestId) {
                return;
            }

            const filteredSlots = category === "Medical"
                ? slots.filter(slot =>
                    String(slot.veterinarianId) ===
                    String(veterinarianSelect.value)
                )
                : slots;

            populateAvailableSlots(filteredSlots, category);

        } catch (error) {

            if (requestId !== slotsRequestId) {
                return;
            }

            console.error(error);

            clearAvailableSlots("Unable to load available times.");

        }
    }

    // -----------------------------
    // Events
    // -----------------------------

    serviceSelect.addEventListener("change", async function () {

        clearAvailableSlots("-- Select a Date First --");

        await loadVeterinarians();

        loadAvailableSlots();
    });

    veterinarianSelect.addEventListener("change", function () {
        loadAvailableSlots();
    });

    if (appointmentDateInput) {
        appointmentDateInput.addEventListener("change", function () {
            loadAvailableSlots();
        });
    }

    if (availableSlotSelect) {
        availableSlotSelect.addEventListener("change", function () {

            if (
                appointmentDateInput &&
                appointmentDateInput.value &&
                availableSlotSelect.value &&
                appointmentDateTimeInput
            ) {
                appointmentDateTimeInput.value =
                    `${appointmentDateInput.value}T${availableSlotSelect.value}`;
            } else if (appointmentDateTimeInput) {
                appointmentDateTimeInput.value = "";
            }
        });
    }

    // -----------------------------
    // Form validation
    // -----------------------------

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

            return;
        }

        if (
            appointmentDateInput &&
            availableSlotSelect &&
            appointmentDateTimeInput
        ) {

            if (
                !appointmentDateInput.value ||
                !availableSlotSelect.value ||
                !appointmentDateTimeInput.value
            ) {
                event.preventDefault();

                if (availableSlotsMessage) {
                    availableSlotsMessage.textContent =
                        "Please select an available date and time.";
                }
            }
        }
    });

    // -----------------------------
    // Initial loading
    // -----------------------------

    loadVeterinarians(
        veterinarianSelect.dataset.selectedValue || ""
    ).then(() => {
        loadAvailableSlots();
    });

});
