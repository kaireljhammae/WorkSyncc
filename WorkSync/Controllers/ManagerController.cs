
using Microsoft.AspNetCore.Mvc;
using WorkSync.Models;
using WorkSync.Services;
using System;
using System.Linq;

namespace WorkSync.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            UpdateUsedCredits();

            var requests = ManagerSampleData.Requests;
            var currentYear = DateTime.Today.Year;

            var managerName = User.Identity?.Name ?? "Manager";

            var firstName = managerName.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            ).FirstOrDefault() ?? "Manager";

            if (firstName.Contains("@"))
            {
                firstName = firstName.Split('@')[0];
            }

            var credits = ManagerSampleData.LeaveCredits
                .Where(c => c.AllocationYear == currentYear)
                .ToList();

            var model = new ManagerDashboardViewModel
            {
                FirstName = firstName,
                TotalEmployees = ManagerSampleData.Employees.Count,
                PendingRequests = requests.Count(r => r.Status == "Pending"),
                ApprovedLeaves = requests.Count(r =>
                    r.RequestType == "Leave" && r.Status == "Approved"),
                OvertimeRequests = requests.Count(r =>
                    r.RequestType == "Overtime"),

                TotalVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.TotalCredits),

                UsedVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.UsedCredits),

                RemainingVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.RemainingCredits),

                TotalSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.TotalCredits),

                UsedSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.UsedCredits),

                RemainingSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.RemainingCredits),

                RecentRequests = requests
                    .OrderByDescending(r => r.DateSubmitted)
                    .Take(5)
                    .ToList()
            };

            return View("Index", model);
        }

        public IActionResult LeaveCredits()
        {
            UpdateUsedCredits();

            var currentYear = DateTime.Today.Year;

            var credits = ManagerSampleData.LeaveCredits
                .Where(c => c.AllocationYear == currentYear)
                .ToList();

            var model = new LeaveCreditsPageViewModel
            {
                AllocationYear = currentYear,

                TotalVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.TotalCredits),

                UsedVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.UsedCredits),

                RemainingVacationCredits = credits
                    .Where(c => c.LeaveType == "Vacation Leave")
                    .Sum(c => c.RemainingCredits),

                TotalSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.TotalCredits),

                UsedSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.UsedCredits),

                RemainingSickCredits = credits
                    .Where(c => c.LeaveType == "Sick Leave")
                    .Sum(c => c.RemainingCredits),

                LeaveCredits = credits,
                Employees = ManagerSampleData.Employees
            };

            return View("LeaveCredits", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateLeaveCredit(
            int employeeId,
            string leaveType,
            decimal totalCredits)
        {
            if (totalCredits < 0)
            {
                TempData["ErrorMessage"] = "Leave credits cannot be negative.";
                return RedirectToAction(nameof(LeaveCredits));
            }

            if (leaveType != "Vacation Leave" && leaveType != "Sick Leave")
            {
                TempData["ErrorMessage"] = "Invalid leave type.";
                return RedirectToAction(nameof(LeaveCredits));
            }

            var credit = ManagerSampleData.LeaveCredits.FirstOrDefault(c =>
                c.EmployeeId == employeeId &&
                c.LeaveType == leaveType &&
                c.AllocationYear == DateTime.Today.Year);

            if (credit == null)
            {
                TempData["ErrorMessage"] = "Leave allocation not found.";
                return RedirectToAction(nameof(LeaveCredits));
            }

            UpdateUsedCredits();

            if (totalCredits < credit.UsedCredits)
            {
                TempData["ErrorMessage"] =
                    "Allocation cannot be lower than the employee's used credits.";

                return RedirectToAction(nameof(LeaveCredits));
            }

            credit.TotalCredits = totalCredits;

            TempData["SuccessMessage"] =
                "Employee leave allocation updated successfully.";

            return RedirectToAction(nameof(LeaveCredits));
        }

        public IActionResult PendingRequests()
        {
            return ShowRequests("All", "Pending Requests");
        }

        public IActionResult LeaveRequests()
        {
            return ShowRequests("Leave", "Leave Requests");
        }

        public IActionResult OvertimeRequests()
        {
            return ShowRequests("Overtime", "Overtime Requests");
        }

        public IActionResult UndertimeRequests()
        {
            return ShowRequests("Undertime", "Undertime Requests");
        }

        public IActionResult RequestHistory()
        {
            var model = new RequestsPageViewModel
            {
                PageTitle = "Request History",
                FilterType = "All",
                Requests = ManagerSampleData.Requests
                    .Where(r => r.Status != "Pending")
                    .OrderByDescending(r => r.DateSubmitted)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult EmployeeManagement()
        {
            return View(ManagerSampleData.Employees);
        }

        private ViewResult ShowRequests(string type, string title)
        {
            var model = new RequestsPageViewModel
            {
                PageTitle = title,
                FilterType = type,
                Requests = ManagerSampleData.Requests
                    .Where(r => r.Status == "Pending")
                    .Where(r => type == "All" || r.RequestType == type)
                    .OrderByDescending(r => r.DateSubmitted)
                    .ToList()
            };

            return View("PendingRequests", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            var request = ManagerSampleData.Requests
                .FirstOrDefault(r => r.Id == id);

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Approved";
                UpdateUsedCredits();

                TempData["SuccessMessage"] =
                    "Request approved successfully.";
            }

            return RedirectToAction(nameof(PendingRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            var request = ManagerSampleData.Requests
                .FirstOrDefault(r => r.Id == id);

            if (request != null && request.Status == "Pending")
            {
                request.Status = "Rejected";

                TempData["SuccessMessage"] =
                    "Request rejected successfully.";
            }

            return RedirectToAction(nameof(PendingRequests));
        }

        private void UpdateUsedCredits()
        {
            var currentYear = DateTime.Today.Year;

            foreach (var credit in ManagerSampleData.LeaveCredits
                .Where(c => c.AllocationYear == currentYear))
            {
                credit.UsedCredits = 0;

                var employee = ManagerSampleData.Employees
                    .FirstOrDefault(e => e.Id == credit.EmployeeId);

                if (employee == null)
                    continue;

                var approvedLeaves = ManagerSampleData.Requests
                    .Where(r =>
                        r.RequestType == "Leave" &&
                        r.Status == "Approved" &&
                        r.EmployeeName == employee.FullName &&
                        r.LeaveType == credit.LeaveType &&
                        r.StartDate.Year == currentYear);

                foreach (var request in approvedLeaves)
                {
                    credit.UsedCredits += CountWorkingDays(
                        request.StartDate,
                        request.EndDate
                    );
                }
            }
        }

        private static int CountWorkingDays(DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
                return 0;

            int workingDays = 0;

            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday &&
                    date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
            }

            return workingDays;
        }
    }
}
