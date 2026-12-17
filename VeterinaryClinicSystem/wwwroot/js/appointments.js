
document.addEventListener("DOMContentLoaded", function () {

    const statusFilter = document.getElementById("statusFilter");
    const dateFilter = document.getElementById("dateFilter");
    const veterinarianFilter = document.getElementById("veterinarianFilter");
    const serviceFilter = document.getElementById("serviceFilter");

    const searchButton = document.getElementById("searchAppointments");
    const resetButton = document.getElementById("resetFilters");
    const message = document.getElementById("filterMessage");

    const rows = document.querySelectorAll(
        "tr[data-appointment-id]"
    );

    if (!searchButton || !resetButton)
        return;

    // Search appointments using the REST API.
    searchButton.addEventListener("click", async function () {

        const params = new URLSearchParams();

        if (statusFilter.value)
            params.append("status", statusFilter.value);

        if (dateFilter.value)
            params.append("date", dateFilter.value);

        if (veterinarianFilter.value.trim())
            params.append("veterinarian", veterinarianFilter.value.trim());

        if (serviceFilter.value.trim())
            params.append("service", serviceFilter.value.trim());

        message.textContent = "Searching...";
        message.className = "mt-3 text-muted";

        searchButton.disabled = true;

        try {
            const response = await fetch(
                `/api/appointments/search?${params.toString()}`,
                {
                    method: "GET",
                    credentials: "same-origin",
                    headers: {
                        "Accept": "application/json"
                    }
                }
            );

            if (!response.ok) {
                throw new Error(`Request failed: ${response.status}`);
            }

            const appointments = await response.json();

            const matchingIds = new Set(
                appointments.map(a => Number(a.id))
            );

            let visibleCount = 0;

            rows.forEach(row => {
                const appointmentId = Number(
                    row.dataset.appointmentId
                );

                const isMatch = matchingIds.has(appointmentId);

                row.hidden = !isMatch;

                if (isMatch)
                    visibleCount++;
            });

            message.textContent =
                `${visibleCount} appointment(s) found.`;

            message.className = "mt-3 text-success";

        } catch (error) {
            console.error("Appointment search error:", error);

            message.textContent =
                "Unable to search appointments. Please try again.";

            message.className = "mt-3 text-danger";

        } finally {
            searchButton.disabled = false;
        }
    });

    // Reset all filters and show all appointments.
    resetButton.addEventListener("click", function () {

        statusFilter.value = "";
        dateFilter.value = "";
        veterinarianFilter.value = "";
        serviceFilter.value = "";

        rows.forEach(row => {
            row.hidden = false;
        });

        message.textContent = "";
        message.className = "mt-3";
    });

});
