
using System;
using System.Collections.Generic;
using WorkSync.Models;

namespace WorkSync.Services
{
    public static class ManagerSampleData
    {
        public static List<EmployeeViewModel> Employees { get; } = new()
        {
            new EmployeeViewModel { Id = 1, FullName = "Alex Morgan", Email = "alex@worksync.com", Department = "IT Department", Position = "IT Specialist" },
            new EmployeeViewModel { Id = 2, FullName = "Jamie Cruz", Email = "jamie@worksync.com", Department = "Human Resources", Position = "HR Assistant" },
            new EmployeeViewModel { Id = 3, FullName = "Taylor Smith", Email = "taylor@worksync.com", Department = "Finance", Position = "Accountant" },
            new EmployeeViewModel { Id = 4, FullName = "Jordan Lee", Email = "jordan@worksync.com", Department = "IT Department", Position = "Web Developer" },
            new EmployeeViewModel { Id = 5, FullName = "Casey Rivera", Email = "casey@worksync.com", Department = "Marketing", Position = "Marketing Assistant" },
            new EmployeeViewModel { Id = 6, FullName = "Morgan Davis", Email = "morgan@worksync.com", Department = "Operations", Position = "Operations Staff" }
        };

        // Employee leave allocations
        // UsedCredits will be calculated from approved leave requests.
        public static List<LeaveCredit> LeaveCredits { get; } = new()
        {
            new LeaveCredit { Id = 1, EmployeeId = 1, EmployeeName = "Alex Morgan", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 2, EmployeeId = 1, EmployeeName = "Alex Morgan", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 },

            new LeaveCredit { Id = 3, EmployeeId = 2, EmployeeName = "Jamie Cruz", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 4, EmployeeId = 2, EmployeeName = "Jamie Cruz", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 },

            new LeaveCredit { Id = 5, EmployeeId = 3, EmployeeName = "Taylor Smith", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 6, EmployeeId = 3, EmployeeName = "Taylor Smith", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 },

            new LeaveCredit { Id = 7, EmployeeId = 4, EmployeeName = "Jordan Lee", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 8, EmployeeId = 4, EmployeeName = "Jordan Lee", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 },

            new LeaveCredit { Id = 9, EmployeeId = 5, EmployeeName = "Casey Rivera", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 10, EmployeeId = 5, EmployeeName = "Casey Rivera", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 },

            new LeaveCredit { Id = 11, EmployeeId = 6, EmployeeName = "Morgan Davis", LeaveType = "Vacation Leave", TotalCredits = 10, UsedCredits = 0 },
            new LeaveCredit { Id = 12, EmployeeId = 6, EmployeeName = "Morgan Davis", LeaveType = "Sick Leave", TotalCredits = 5, UsedCredits = 0 }
        };

        public static List<RequestItem> Requests { get; } = new()
        {
            new RequestItem
            {
                Id = 1,
                EmployeeName = "Alex Morgan",
                Department = "IT Department",
                RequestType = "Leave",
                LeaveType = "Vacation Leave",
                DateSubmitted = DateTime.Today.AddDays(-1),
                StartDate = DateTime.Today.AddDays(3),
                EndDate = DateTime.Today.AddDays(5),
                Reason = "Personal matters",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 2,
                EmployeeName = "Jamie Cruz",
                Department = "Human Resources",
                RequestType = "Overtime",
                DateSubmitted = DateTime.Today,
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(1),
                Reason = "Monthly report completion",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 3,
                EmployeeName = "Taylor Smith",
                Department = "Finance",
                RequestType = "Undertime",
                DateSubmitted = DateTime.Today.AddDays(-2),
                StartDate = DateTime.Today.AddDays(2),
                EndDate = DateTime.Today.AddDays(2),
                Reason = "Personal appointment",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 4,
                EmployeeName = "Jordan Lee",
                Department = "IT Department",
                RequestType = "Leave",
                LeaveType = "Vacation Leave",
                DateSubmitted = DateTime.Today.AddDays(-3),
                StartDate = DateTime.Today.AddDays(7),
                EndDate = DateTime.Today.AddDays(8),
                Reason = "Family event",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 5,
                EmployeeName = "Casey Rivera",
                Department = "Marketing",
                RequestType = "Overtime",
                DateSubmitted = DateTime.Today.AddDays(-1),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today,
                Reason = "Marketing campaign preparation",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 6,
                EmployeeName = "Morgan Davis",
                Department = "Operations",
                RequestType = "Undertime",
                DateSubmitted = DateTime.Today,
                StartDate = DateTime.Today.AddDays(4),
                EndDate = DateTime.Today.AddDays(4),
                Reason = "Important personal commitment",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 7,
                EmployeeName = "Alex Morgan",
                Department = "IT Department",
                RequestType = "Overtime",
                DateSubmitted = DateTime.Today.AddDays(-4),
                StartDate = DateTime.Today.AddDays(2),
                EndDate = DateTime.Today.AddDays(2),
                Reason = "System maintenance",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 8,
                EmployeeName = "Jamie Cruz",
                Department = "Human Resources",
                RequestType = "Leave",
                LeaveType = "Vacation Leave",
                DateSubmitted = DateTime.Today.AddDays(-2),
                StartDate = DateTime.Today.AddDays(10),
                EndDate = DateTime.Today.AddDays(11),
                Reason = "Vacation",
                Status = "Pending"
            },

            new RequestItem
            {
                Id = 9,
                EmployeeName = "Taylor Smith",
                Department = "Finance",
                RequestType = "Leave",
                LeaveType = "Vacation Leave",
                DateSubmitted = DateTime.Today.AddDays(-8),
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(-4),
                Reason = "Family vacation",
                Status = "Approved"
            },

            new RequestItem
            {
                Id = 10,
                EmployeeName = "Jordan Lee",
                Department = "IT Department",
                RequestType = "Leave",
                LeaveType = "Vacation Leave",
                DateSubmitted = DateTime.Today.AddDays(-10),
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(-6),
                Reason = "Personal leave",
                Status = "Approved"
            },

            new RequestItem
            {
                Id = 11,
                EmployeeName = "Casey Rivera",
                Department = "Marketing",
                RequestType = "Overtime",
                DateSubmitted = DateTime.Today.AddDays(-9),
                StartDate = DateTime.Today.AddDays(-6),
                EndDate = DateTime.Today.AddDays(-6),
                Reason = "Event preparation",
                Status = "Approved"
            },

            new RequestItem
            {
                Id = 12,
                EmployeeName = "Morgan Davis",
                Department = "Operations",
                RequestType = "Undertime",
                DateSubmitted = DateTime.Today.AddDays(-6),
                StartDate = DateTime.Today.AddDays(-3),
                EndDate = DateTime.Today.AddDays(-3),
                Reason = "Personal commitment",
                Status = "Rejected"
            }
        };
    }
}
