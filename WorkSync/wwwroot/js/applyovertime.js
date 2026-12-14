
console.log("WorkSync Apply Overtime JavaScript loaded!");

document.addEventListener("DOMContentLoaded", function () {

    // FORM ELEMENTS
    const form = document.getElementById("overtimeForm");
    const overtimeDate = document.getElementById("overtimeDate");
    const startTime = document.getElementById("startTime");
    const endTime = document.getElementById("endTime");
    const duration = document.getElementById("overtimeDuration");
    const reason = document.getElementById("overtimeReason");
    const characterCount = document.getElementById("overtimeCharacterCount");

    // MODAL ELEMENTS
    const submitModalElement = document.getElementById("overtimeSubmitModal");
    const discardModalElement = document.getElementById("overtimeDiscardModal");
    const confirmSubmitButton = document.getElementById("confirmOvertimeSubmit");
    const confirmDiscardButton = document.getElementById("confirmOvertimeDiscard");

    // CHECK REQUIRED ELEMENTS
    if (
        !(form instanceof HTMLFormElement) ||
        !(overtimeDate instanceof HTMLInputElement) ||
        !(startTime instanceof HTMLInputElement) ||
        !(endTime instanceof HTMLInputElement) ||
        !(reason instanceof HTMLTextAreaElement) ||
        !(duration instanceof HTMLElement) ||
        !(characterCount instanceof HTMLElement) ||
        !(submitModalElement instanceof HTMLElement) ||
        !(discardModalElement instanceof HTMLElement) ||
        !(confirmSubmitButton instanceof HTMLButtonElement) ||
        !(confirmDiscardButton instanceof HTMLButtonElement)
    ) {
        console.error("Apply Overtime elements could not be found.");
        return;
    }

    if (typeof bootstrap === "undefined" || !bootstrap.Modal) {
        console.error("Bootstrap Modal is not available.");
        return;
    }

    const submitModal = bootstrap.Modal.getOrCreateInstance(submitModalElement);
    const discardModal = bootstrap.Modal.getOrCreateInstance(discardModalElement);

    // STATE
    let hasChanges = false;
    let confirmedSubmit = false;
    let pendingUrl = null;

    // GET LOCAL DATE
    function getLocalDate() {
        const today = new Date();
        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, "0");
        const day = String(today.getDate()).padStart(2, "0");

        return `${year}-${month}-${day}`;
    }

    overtimeDate.min = getLocalDate();

    // CALCULATE OVERTIME HOURS
    function calculateDuration() {

        const startValue = startTime.value;
        const endValue = endTime.value;

        if (!startValue || !endValue) {
            duration.textContent = "Not selected";
            return;
        }

        const [startHour, startMinute] = startValue.split(":").map(Number);
        const [endHour, endMinute] = endValue.split(":").map(Number);

        const startMinutes = startHour * 60 + startMinute;
        const endMinutes = endHour * 60 + endMinute;

        if (endMinutes <= startMinutes) {
            duration.textContent = "Invalid time range";
            return;
        }

        const totalMinutes = endMinutes - startMinutes;
        const hours = Math.floor(totalMinutes / 60);
        const minutes = totalMinutes % 60;

        let result = "";

        if (hours > 0) {
            result += `${hours} hour${hours !== 1 ? "s" : ""}`;
        }

        if (minutes > 0) {
            if (result) result += " ";
            result += `${minutes} minute${minutes !== 1 ? "s" : ""}`;
        }

        duration.textContent = result || "0 hours";
    }

    // CHARACTER COUNTER
    function updateCharacterCount() {
        characterCount.textContent = String(reason.value.length);
    }

    // MARK FORM AS CHANGED
    function markAsChanged() {
        hasChanges = true;
    }

    form.addEventListener("input", markAsChanged);
    form.addEventListener("change", markAsChanged);

    // TIME EVENTS
    startTime.addEventListener("change", calculateDuration);
    endTime.addEventListener("change", calculateDuration);

    // REASON COUNTER
    reason.addEventListener("input", updateCharacterCount);

    // SUBMIT FORM
    form.addEventListener("submit", function (event) {

        event.preventDefault();

        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        if (endTime.value <= startTime.value) {
            endTime.setCustomValidity(
                "End time must be later than start time."
            );

            endTime.reportValidity();
            endTime.setCustomValidity("");
            return;
        }

        if (overtimeDate.value < getLocalDate()) {
            overtimeDate.setCustomValidity(
                "Overtime date cannot be in the past."
            );

            overtimeDate.reportValidity();
            overtimeDate.setCustomValidity("");
            return;
        }

        if (reason.value.trim().length < 10) {
            reason.setCustomValidity(
                "Reason must contain at least 10 characters."
            );

            reason.reportValidity();
            reason.setCustomValidity("");
            return;
        }

        submitModal.show();
    });

    // CONFIRM SUBMISSION
    confirmSubmitButton.addEventListener("click", function () {

        confirmedSubmit = true;
        hasChanges = false;

        confirmSubmitButton.disabled = true;

        // Actually submit to EmployeeController.
        form.submit();
    });

    // INTERCEPT INTERNAL NAVIGATION
    document.addEventListener("click", function (event) {

        const target = event.target;

        if (!(target instanceof Element)) return;

        const link = target.closest("a");

        if (!(link instanceof HTMLAnchorElement)) return;

        if (!hasChanges || confirmedSubmit) return;

        if (
            link.target === "_blank" ||
            link.hasAttribute("download") ||
            link.getAttribute("href")?.startsWith("#") ||
            link.hasAttribute("data-bs-toggle")
        ) {
            return;
        }

        const destination = new URL(link.href, window.location.href);

        if (destination.origin !== window.location.origin) return;

        event.preventDefault();

        pendingUrl = link.href;
        discardModal.show();
    });

    // CONFIRM DISCARD
    confirmDiscardButton.addEventListener("click", function () {

        hasChanges = false;

        discardModal.hide();

        if (pendingUrl) {
            window.location.href = pendingUrl;
        }
    });

    // WARN BEFORE CLOSING OR REFRESHING
    window.addEventListener("beforeunload", function (event) {

        if (hasChanges && !confirmedSubmit) {
            event.preventDefault();
            event.returnValue = "";
        }
    });

    // RESET FORM
    form.addEventListener("reset", function () {

        hasChanges = false;

        setTimeout(function () {
            duration.textContent = "Not selected";
            characterCount.textContent = "0";
            overtimeDate.min = getLocalDate();
        }, 0);
    });

    console.log("Apply Overtime functionality initialized successfully!");

});
