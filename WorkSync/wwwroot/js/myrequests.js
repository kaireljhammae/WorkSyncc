
console.log("WorkSync My Requests JavaScript loaded!");

document.addEventListener("DOMContentLoaded", function () {

    // ELEMENTS
    const statusFilter = document.getElementById("statusFilter");
    const searchInput = document.getElementById("searchRequest");
    const requestTable = document.getElementById("requestTable");
    const noRequests = document.getElementById("noRequests");

    const detailsModal = document.getElementById("requestDetailsModal");

    // CHECK REQUIRED ELEMENTS
    if (
        !(statusFilter instanceof HTMLSelectElement) ||
        !(searchInput instanceof HTMLInputElement) ||
        !(requestTable instanceof HTMLTableSectionElement) ||
        !(noRequests instanceof HTMLElement) ||
        !(detailsModal instanceof HTMLElement)
    ) {
        console.error("My Requests elements could not be found.");
        return;
    }

    // FILTER REQUESTS
    function filterRequests() {

        const selectedStatus = statusFilter.value.toLowerCase();
        const searchText = searchInput.value.trim().toLowerCase();

        const rows = requestTable.querySelectorAll("tr");

        let visibleCount = 0;

        rows.forEach(function (row) {

            if (!(row instanceof HTMLTableRowElement)) return;

            const rowStatus =
                row.getAttribute("data-status")?.toLowerCase() || "";

            const rowSearch =
                row.getAttribute("data-search")?.toLowerCase() || "";

            const matchesStatus =
                selectedStatus === "all" ||
                selectedStatus === rowStatus;

            const matchesSearch =
                rowSearch.includes(searchText);

            if (matchesStatus && matchesSearch) {
                row.style.display = "";
                visibleCount++;
            } else {
                row.style.display = "none";
            }
        });

        noRequests.classList.toggle("d-none", visibleCount > 0);
    }

    statusFilter.addEventListener("change", filterRequests);
    searchInput.addEventListener("input", filterRequests);

    // REQUEST DETAILS MODAL
    detailsModal.addEventListener("show.bs.modal", function (event) {

        const button = event.relatedTarget;

        if (!(button instanceof HTMLElement)) return;

        const details = {
            detailType: button.dataset.type || "Not specified",
            detailFiled: button.dataset.filed || "Not specified",
            detailPeriod: button.dataset.period || "Not specified",
            detailDuration: button.dataset.duration || "Not specified",
            detailStatus: button.dataset.status || "Not specified",
            detailReason: button.dataset.reason || "No reason provided."
        };

        Object.entries(details).forEach(function ([id, value]) {

            const element = document.getElementById(id);

            if (element) {
                element.textContent = value;
            }
        });
    });

    console.log("My Requests functionality initialized successfully!");

});
