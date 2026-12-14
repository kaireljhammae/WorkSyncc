using System.ComponentModel.DataAnnotations;

namespace WorkSync.Models.ViewModels
{
    public class MyAccountViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [EmailAddress]
        public string Email { get; set; } = "";

        [Phone]
        [StringLength(20)]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = "";

        [StringLength(100)]
        public string Department { get; set; } = "";

        [StringLength(100)]
        public string Position { get; set; } = "";

        public string Role { get; set; } = "";

        public string? ProfilePicture { get; set; }
    }
}