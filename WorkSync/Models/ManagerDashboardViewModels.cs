
using System;
using System.Collections.Generic;

namespace WorkSync.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Department { get; set; } = "";
        public string Position { get; set; } = "";
        public string EmploymentStatus { get; set; } = "Active";
    }

    public class RequestItem
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = "";
        public string Department { get; set; } = "";
        public string RequestType { get; set; } = "";

        // Applies when RequestType is Leave.
        public string LeaveType { get; set; } = "Vacation Leave";

        public DateTime DateSubmitted { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = "";
        public string Status { get; set; } = "Pending";
    }

    public class ManagerDashboardViewModel
    {
        public string FirstName { get; set; } = "Manager";

        public int TotalEmployees { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedLeaves { get; set; }
        public int OvertimeRequests { get; set; }

        public decimal TotalVacationCredits { get; set; }
        public decimal UsedVacationCredits { get; set; }
        public decimal RemainingVacationCredits { get; set; }

        public decimal TotalSickCredits { get; set; }
        public decimal UsedSickCredits { get; set; }
        public decimal RemainingSickCredits { get; set; }

        public List<RequestItem> RecentRequests { get; set; } = new();
    }

    public class RequestsPageViewModel
    {
        public string PageTitle { get; set; } = "";
        public string FilterType { get; set; } = "All";

        public List<RequestItem> Requests { get; set; } = new();
    }

    public class LeaveCreditsPageViewModel
    {
        public int AllocationYear { get; set; }

        public decimal TotalVacationCredits { get; set; }
        public decimal UsedVacationCredits { get; set; }
        public decimal RemainingVacationCredits { get; set; }

        public decimal TotalSickCredits { get; set; }
        public decimal UsedSickCredits { get; set; }
        public decimal RemainingSickCredits { get; set; }

        public List<LeaveCredit> LeaveCredits { get; set; } = new();
        public List<EmployeeViewModel> Employees { get; set; } = new();
    }
}
