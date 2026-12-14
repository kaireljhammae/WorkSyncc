
console.log("WorkSync Apply Leave JavaScript loaded!");

document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("leaveApplicationForm");
    const startDate = document.getElementById("startDate");
    const endDate = document.getElementById("endDate");
    const duration = document.getElementById("leaveDuration");
    const reason = document.getElementById("reason");
    const characterCount = document.getElementById("characterCount");

    const submitModalElement = document.getElementById("submitConfirmModal");
    const confirmSubmitButton = document.getElementById("confirmSubmitButton");

    const discardModalElement = document.getElementById("discardConfirmModal");
    const confirmDiscardButton = document.getElementById("confirmDiscardButton");

    if (
        !(form instanceof HTMLFormElement) ||
        !(startDate instanceof HTMLInputElement) ||
        !(endDate instanceof HTMLInputElement) ||
        !(duration instanceof HTMLElement) ||
        !(reason instanceof HTMLTextAreaElement) ||
        !(characterCount instanceof HTMLElement) ||
        !(submitModalElement instanceof HTMLElement) ||
        !(confirmSubmitButton instanceof HTMLButtonElement) ||
        !(discardModalElement instanceof HTMLElement) ||
        !(confirmDiscardButton instanceof HTMLButtonElement)
    ) {
        console.error("Some Apply Leave elements are missing.");
        return;
    }

    if (typeof bootstrap === "undefined" || !bootstrap.Modal) {
        console.error("Bootstrap JavaScript is not loaded.");
        return;
    }

    const submitModal = new bootstrap.Modal(submitModalElement);
    const discardModal = new bootstrap.Modal(discardModalElement);

    let hasChanges = false;
    let confirmedSubmit = false;
    let destinationUrl = "";

    // DATE SETTINGS
    const today = new Date();

    const localToday = new Date(
        today.getTime() - today.getTimezoneOffset() * 60000
    ).toISOString().split("T")[0];

    startDate.min = localToday;
    endDate.min = localToday;

    // TRACK FORM CHANGES
    function markChanged() {
        hasChanges = true;
    }

    form.addEventListener("input", markChanged);
    form.addEventListener("change", markChanged);

    // UPDATE DURATION
    function updateDuration() {
        if (!startDate.value || !endDate.value) {
            duration.textContent = "Not selected";
            return;
        }

        const start = new Date(startDate.value + "T00:00:00");
        const end = new Date(endDate.value + "T00:00:00");

        const difference = Math.round(
            (end.getTime() - start.getTime()) / 86400000
        ) + 1;

        if (difference <= 0) {
            duration.textContent = "Invalid date range";
            return;
        }

        duration.textContent =
            difference + (difference === 1 ? " day" : " days");
    }

    // START DATE
    startDate.addEventListener("change", function () {
        endDate.min = startDate.value || localToday;

        if (endDate.value && endDate.value < startDate.value) {
            endDate.value = "";
        }

        updateDuration();
    });

    // END DATE
    endDate.addEventListener("change", updateDuration);

    // CHARACTER COUNTER
    reason.addEventListener("input", function () {
        characterCount.textContent = reason.value.length.toString();
    });

    // SUBMIT CONFIRMATION
    form.addEventListener("submit", function (event) {
        event.preventDefault();

        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        if (endDate.value < startDate.value) {
            endDate.setCustomValidity(
                "End date cannot be earlier than start date."
            );

            endDate.reportValidity();
            endDate.setCustomValidity("");
            return;
        }

        submitModal.show();
    });

    // CONFIRM SUBMISSION
    confirmSubmitButton.addEventListener("click", function () {
        confirmedSubmit = true;
        hasChanges = false;

        HTMLFormElement.prototype.submit.call(form);
    });

    // RESET FORM
    form.addEventListener("reset", function () {
        setTimeout(function () {
            duration.textContent = "Not selected";
            characterCount.textContent = "0";

            startDate.min = localToday;
            endDate.min = localToday;

            hasChanges = false;
        }, 0);
    });

    // WORKSPACE NAVIGATION WARNING
    document.addEventListener("click", function (event) {
        const target = event.target;

        if (!(target instanceof Element)) return;

        const link = target.closest("a[href]");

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

        destinationUrl = destination.href;
        discardModal.show();
    });

    // CONFIRM DISCARD
    confirmDiscardButton.addEventListener("click", function () {
        if (!destinationUrl) return;

        hasChanges = false;

        const destination = destinationUrl;
        destinationUrl = "";

        window.location.assign(destination);
    });

    // BROWSER REFRESH / CLOSE WARNING
    window.addEventListener("beforeunload", function (event) {
        if (hasChanges && !confirmedSubmit) {
            event.preventDefault();
            event.returnValue = "";
        }
    });

    console.log("Apply Leave functionality initialized successfully!");
});
