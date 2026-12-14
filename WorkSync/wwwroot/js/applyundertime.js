
console.log("WorkSync Apply Undertime JavaScript loaded!");

document.addEventListener("DOMContentLoaded", function () {

    // FORM ELEMENTS
    const form = document.getElementById("undertimeForm");
    const undertimeType = document.getElementById("undertimeType");
    const undertimeDate = document.getElementById("undertimeDate");
    const startTime = document.getElementById("startTime");
    const endTime = document.getElementById("endTime");
    const duration = document.getElementById("undertimeDuration");
    const reason = document.getElementById("reason");
    const characterCount = document.getElementById("undertimeCharacterCount");

    // MODAL ELEMENTS
    const submitModalElement = document.getElementById("undertimeSubmitModal");
    const discardModalElement = document.getElementById("undertimeDiscardModal");
    const confirmSubmitButton = document.getElementById("confirmUndertimeSubmit");
    const confirmDiscardButton = document.getElementById("confirmUndertimeDiscard");

    // CHECK REQUIRED ELEMENTS
    if (
        !(form instanceof HTMLFormElement) ||
        !(undertimeType instanceof HTMLSelectElement) ||
        !(undertimeDate instanceof HTMLInputElement) ||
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
        console.error("Apply Undertime elements could not be found.");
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

    undertimeDate.min = getLocalDate();

    // CALCULATE UNDERTIME
    function calculateDuration() {

        const type = undertimeType.value;
        const actualValue = startTime.value;
        const scheduledValue = endTime.value;

        if (!type || !actualValue || !scheduledValue) {
            duration.textContent = "Not selected";
            return;
        }

        const [actualHour, actualMinute] = actualValue.split(":").map(Number);
        const [scheduledHour, scheduledMinute] = scheduledValue.split(":").map(Number);

        const actualMinutes = actualHour * 60 + actualMinute;
        const scheduledMinutes = scheduledHour * 60 + scheduledMinute;

        let totalMinutes = 0;

        if (type === "Late Arrival") {
            totalMinutes = actualMinutes - scheduledMinutes;
        }
        else if (type === "Early Departure") {
            totalMinutes = scheduledMinutes - actualMinutes;
        }

        if (totalMinutes <= 0) {
            duration.textContent = "Invalid time range";
            return;
        }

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

        duration.textContent = result || "0 minutes";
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

    // TIME AND TYPE EVENTS
    undertimeType.addEventListener("change", calculateDuration);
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

        // VALIDATE UNDERTIME DATE
        if (undertimeDate.value < getLocalDate()) {
            undertimeDate.setCustomValidity(
                "Undertime date cannot be in the past."
            );

            undertimeDate.reportValidity();
            undertimeDate.setCustomValidity("");
            return;
        }

        // VALIDATE LATE ARRIVAL
        if (
            undertimeType.value === "Late Arrival" &&
            startTime.value <= endTime.value
        ) {
            startTime.setCustomValidity(
                "Actual arrival must be later than scheduled time."
            );

            startTime.reportValidity();
            startTime.setCustomValidity("");
            return;
        }

        // VALIDATE EARLY DEPARTURE
        if (
            undertimeType.value === "Early Departure" &&
            startTime.value >= endTime.value
        ) {
            startTime.setCustomValidity(
                "Actual departure must be earlier than scheduled time."
            );

            startTime.reportValidity();
            startTime.setCustomValidity("");
            return;
        }

        // VALIDATE REASON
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
            undertimeDate.min = getLocalDate();
        }, 0);
    });

    console.log("Apply Undertime functionality initialized successfully!");

});
