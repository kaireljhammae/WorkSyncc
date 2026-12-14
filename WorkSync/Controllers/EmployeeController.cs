
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSync.Models;
using WorkSync.Services;

namespace WorkSync.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly LeaveRequestStore _leaveRequestStore;
        private readonly EmployeeRequestStore _employeeRequestStore;

        public EmployeeController(
            LeaveRequestStore leaveRequestStore,
            EmployeeRequestStore employeeRequestStore)
        {
            _leaveRequestStore = leaveRequestStore;
            _employeeRequestStore = employeeRequestStore;
        }

        public IActionResult Index()
        {
            string employeeId = User.Identity?.Name ?? "";

            var requests = _employeeRequestStore.GetByEmployee(employeeId);

            return View(requests);
        }

        public IActionResult MyRequests()
        {
            string employeeId = User.Identity?.Name ?? "";

            var requests = _employeeRequestStore.GetByEmployee(employeeId);

            return View(requests);
        }

        [HttpGet]
        public IActionResult ApplyLeave()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyLeave(LeaveRequest request)
        {
            if (request.EndDate.Date < request.StartDate.Date)
            {
                ModelState.AddModelError(
                    nameof(request.EndDate),
                    "End date cannot be earlier than start date."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            request.EmployeeId = User.Identity?.Name ?? "";
            request.FiledDate = DateTime.Now;
            request.Status = "Pending";

            // Keep the existing leave storage.
            _leaveRequestStore.Add(request);

            // Also add it to the shared request storage.
            var employeeRequest = new EmployeeRequest
            {
                EmployeeId = request.EmployeeId,
                RequestType = "Leave",
                RequestName = request.LeaveType,
                FiledDate = request.FiledDate,
                Status = request.Status,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Reason = request.Reason
            };

            _employeeRequestStore.Add(employeeRequest);

            TempData["SuccessMessage"] =
                "Your leave request has been submitted successfully!";

            return RedirectToAction(nameof(MyRequests));
        }

        [HttpGet]
        public IActionResult ApplyOvertime()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyOvertime(EmployeeRequest request)
        {
            // Validate overtime date.
            if (!request.RequestDate.HasValue ||
                request.RequestDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(request.RequestDate),
                    "Please select a valid overtime date."
                );
            }

            // Validate start and end times.
            if (!request.StartTime.HasValue || !request.EndTime.HasValue)
            {
                ModelState.AddModelError(
                    nameof(request.StartTime),
                    "Please provide both start and end times."
                );
            }
            else if (request.EndTime.Value <= request.StartTime.Value)
            {
                ModelState.AddModelError(
                    nameof(request.EndTime),
                    "End time must be later than start time."
                );
            }

            // Validate reason.
            if (string.IsNullOrWhiteSpace(request.Reason) ||
                request.Reason.Trim().Length < 10 ||
                request.Reason.Length > 500)
            {
                ModelState.AddModelError(
                    nameof(request.Reason),
                    "Reason must be between 10 and 500 characters."
                );
            }

            // Return to the form if validation fails.
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            // Calculate overtime duration.
            int durationMinutes = (int)(
                request.EndTime!.Value - request.StartTime!.Value
            ).TotalMinutes;

            // Set request information.
            request.EmployeeId = User.Identity?.Name ?? "";
            request.RequestType = "Overtime";
            request.RequestName = "Overtime";
            request.FiledDate = DateTime.Now;
            request.Status = "Pending";
            request.DurationMinutes = durationMinutes;
            request.Reason = request.Reason.Trim();

            // Save to shared request storage.
            _employeeRequestStore.Add(request);

            TempData["SuccessMessage"] =
                "Your overtime request has been submitted successfully!";

            return RedirectToAction(nameof(MyRequests));
        }

        [HttpGet]
        public IActionResult ApplyUndertime()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyUndertime(EmployeeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RequestName))
            {
                ModelState.AddModelError(
                    nameof(request.RequestName),
                    "Please select an undertime type."
                );
            }

            if (!request.RequestDate.HasValue ||
                request.RequestDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(request.RequestDate),
                    "Please select a valid undertime date."
                );
            }

            if (!request.StartTime.HasValue || !request.EndTime.HasValue)
            {
                ModelState.AddModelError(
                    nameof(request.StartTime),
                    "Please provide both times."
                );
            }

            if (string.IsNullOrWhiteSpace(request.Reason) ||
                request.Reason.Trim().Length < 10 ||
                request.Reason.Length > 500)
            {
                ModelState.AddModelError(
                    nameof(request.Reason),
                    "Reason must be between 10 and 500 characters."
                );
            }

            if (request.StartTime.HasValue && request.EndTime.HasValue)
            {
                if (request.RequestName == "Late Arrival" &&
                    request.StartTime.Value <= request.EndTime.Value)
                {
                    ModelState.AddModelError(
                        nameof(request.StartTime),
                        "Actual arrival must be later than scheduled time."
                    );
                }

                if (request.RequestName == "Early Departure" &&
                    request.StartTime.Value >= request.EndTime.Value)
                {
                    ModelState.AddModelError(
                        nameof(request.StartTime),
                        "Actual departure must be earlier than scheduled time."
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            int durationMinutes;

            if (request.RequestName == "Late Arrival")
            {
                durationMinutes = (int)(
                    request.StartTime!.Value - request.EndTime!.Value
                ).TotalMinutes;
            }
            else
            {
                durationMinutes = (int)(
                    request.EndTime!.Value - request.StartTime!.Value
                ).TotalMinutes;
            }

            request.EmployeeId = User.Identity?.Name ?? "";
            request.RequestType = "Undertime";
            request.FiledDate = DateTime.Now;
            request.Status = "Pending";
            request.DurationMinutes = durationMinutes;
            request.Reason = request.Reason.Trim();

            _employeeRequestStore.Add(request);

            TempData["SuccessMessage"] =
                "Your undertime request has been submitted successfully!";

            return RedirectToAction(nameof(MyRequests));
        }

    }
}
