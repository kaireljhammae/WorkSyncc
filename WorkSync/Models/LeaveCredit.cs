
namespace WorkSync.Models
{
    public class LeaveCredit
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = "";

        public string LeaveType { get; set; } = "";

        public decimal TotalCredits { get; set; }

        public decimal UsedCredits { get; set; }

        public int AllocationYear { get; set; } = DateTime.Now.Year;

        public decimal RemainingCredits =>
            Math.Max(0, TotalCredits - UsedCredits);
    }
}
