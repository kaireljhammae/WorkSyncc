
namespace WorkSync.Models
{
    public class EmployeeRequest
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        // Leave, Overtime, or Undertime
        public string RequestType { get; set; } = string.Empty;

        // Example: Vacation Leave, Overtime, Late Arrival
        public string RequestName { get; set; } = string.Empty;

        public DateTime FiledDate { get; set; }

        public string Status { get; set; } = "Pending";

        // Used for leave applications
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        // Used for overtime and undertime
        public DateTime? RequestDate { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        // Duration in minutes for overtime and undertime
        public int? DurationMinutes { get; set; }

        public string Reason { get; set; } = string.Empty;

        public int? DurationDays =>
            StartDate.HasValue && EndDate.HasValue
                ? (EndDate.Value.Date - StartDate.Value.Date).Days + 1
                : null;
    }
}
