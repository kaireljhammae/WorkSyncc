
document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // SEARCH AND FILTER
    // ==========================================

    const searchInput = document.getElementById("creditSearch");
    const filterInput = document.getElementById("leaveTypeFilter");
    const tableBody = document.getElementById("creditTableBody");
    const noResults = document.getElementById("noCreditResults");

    function filterCredits() {

        if (!searchInput || !filterInput || !tableBody || !noResults) {
            return;
        }

        const searchValue = searchInput.value.toLowerCase().trim();
        const filterValue = filterInput.value.toLowerCase();

        const rows = tableBody.querySelectorAll(".credit-row");
        let visibleCount = 0;

        rows.forEach(function (row) {

            const employeeName =
                (row.getAttribute("data-employee") || "").toLowerCase();

            const leaveType =
                (row.getAttribute("data-leave-type") || "").toLowerCase();

            const matchesSearch = employeeName.includes(searchValue);

            const matchesFilter =
                filterValue === "all" ||
                filterValue === "" ||
                leaveType === filterValue;

            const showRow = matchesSearch && matchesFilter;

            row.hidden = !showRow;

            if (showRow) {
                visibleCount++;
            }

        });

        noResults.classList.toggle("d-none", visibleCount > 0);
    }

    if (searchInput) {
        searchInput.addEventListener("input", filterCredits);
    }

    if (filterInput) {
        filterInput.addEventListener("change", filterCredits);
    }


    // ==========================================
    // EDIT MODAL ELEMENTS
    // ==========================================

    const modal = document.getElementById("editCreditModal");

    const employeeIdInput = document.getElementById("editEmployeeId");
    const employeeNameInput = document.getElementById("editEmployeeName");
    const leaveTypeInput = document.getElementById("editLeaveType");
    const leaveTypeDisplay = document.getElementById("editLeaveTypeDisplay");
    const totalCreditsInput = document.getElementById("editTotalCredits");

    if (
        !modal ||
        !employeeIdInput ||
        !employeeNameInput ||
        !leaveTypeInput ||
        !leaveTypeDisplay ||
        !totalCreditsInput
    ) {
        console.error("Leave Credits modal elements are missing.");
        return;
    }


    // ==========================================
    // OPEN EDIT MODAL
    // ==========================================

    function openEditModal(button) {

        const employeeId =
            button.getAttribute("data-employee-id") || "";

        const employeeName =
            button.getAttribute("data-employee-name") || "";

        const selectedLeaveType =
            button.getAttribute("data-leave-type") || "";

        const rawCredits =
            button.getAttribute("data-total-credits") || "0";

        const credits = Number(rawCredits);

        employeeIdInput.value = employeeId;
        employeeNameInput.value = employeeName;

        leaveTypeInput.value = selectedLeaveType;
        leaveTypeDisplay.value = selectedLeaveType;

        totalCreditsInput.value = Number.isFinite(credits)
            ? String(Math.round(credits))
            : "0";

        modal.classList.add("is-open");
        modal.setAttribute("aria-hidden", "false");

        document.body.classList.add("credit-modal-open");

        window.setTimeout(function () {
            totalCreditsInput.focus();
            totalCreditsInput.select();
        }, 100);
    }


    // ==========================================
    // CLOSE EDIT MODAL
    // ==========================================

    function closeEditModal() {

        modal.classList.remove("is-open");
        modal.setAttribute("aria-hidden", "true");

        document.body.classList.remove("credit-modal-open");
    }


    // ==========================================
    // WHOLE NUMBERS ONLY
    // ==========================================

    totalCreditsInput.addEventListener("input", function () {

        this.value = this.value.replace(/[^0-9]/g, "");

        this.setCustomValidity("");

    });


    // ==========================================
    // FORM VALIDATION
    // ==========================================

    const editForm = modal.querySelector("form");

    if (editForm) {

        editForm.addEventListener("submit", function (event) {

            const enteredCredits = Number(totalCreditsInput.value);

            if (
                totalCreditsInput.value.trim() === "" ||
                !Number.isInteger(enteredCredits) ||
                enteredCredits < 0
            ) {

                event.preventDefault();

                totalCreditsInput.setCustomValidity(
                    "Please enter a valid whole number of credits."
                );

                totalCreditsInput.reportValidity();

                return;
            }

            totalCreditsInput.setCustomValidity("");

        });

    }


    // ==========================================
    // EDIT BUTTON AND CLOSE BUTTONS
    // ==========================================

    document.addEventListener("click", function (event) {

        const target = event.target;

        if (!(target instanceof Element)) {
            return;
        }

        const editButton = target.closest(".edit-credit-btn");

        if (editButton) {

            event.preventDefault();

            openEditModal(editButton);

            return;
        }

        if (target.closest(".close-credit-modal")) {

            closeEditModal();

            return;
        }

        if (target === modal) {

            closeEditModal();

        }

    });


    // ==========================================
    // ESCAPE KEY
    // ==========================================

    document.addEventListener("keydown", function (event) {

        if (
            event.key === "Escape" &&
            modal.classList.contains("is-open")
        ) {

            closeEditModal();

        }

    });

});
