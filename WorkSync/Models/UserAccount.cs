namespace WorkSync.Models
{
    public class UserAccount
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Employee";

        // Employee profile information
        public string ContactNumber { get; set; } = "";
        public string Department { get; set; } = "";
        public string Position { get; set; } = "";

        // Profile picture
        public string? ProfilePicture { get; set; }
    }
}