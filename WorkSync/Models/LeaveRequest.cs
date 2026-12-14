
using System.ComponentModel.DataAnnotations;

namespace WorkSync.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a leave type.")]
        public string LeaveType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a start date.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please select an end date.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Please provide a reason.")]
        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Reason must be between 10 and 500 characters.")]
        public string Reason { get; set; } = string.Empty;

        public DateTime FiledDate { get; set; }

        public string Status { get; set; } = "Pending";

        public int DurationDays =>
            (EndDate.Date - StartDate.Date).Days + 1;
    }
}
