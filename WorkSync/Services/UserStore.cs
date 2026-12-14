
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using WorkSync.Models;

namespace WorkSync.Services
{
    public class UserStore
    {
        private readonly ConcurrentDictionary<string, UserAccount> users =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly PasswordHasher<UserAccount> hasher = new();

        public UserStore()
        {
            var manager = new UserAccount
            {
                FullName = "System Manager",
                Email = "manager@worksync.com",
                Role = "Manager"
            };

            manager.PasswordHash =
                hasher.HashPassword(manager, "Manager123!");

            users.TryAdd(manager.Email, manager);

            var employee = new UserAccount
            {
                FullName = "Ichi the Witch",
                Email = "ichi@example.com",
                Role = "Employee"
            };

            employee.PasswordHash =
                hasher.HashPassword(employee, "Ichi123!");

            users.TryAdd(employee.Email, employee);
        }

        public bool Register(
            string fullName,
            string email,
            string password,
            string role = "Employee")
        {
            if (role != "Employee" && role != "Manager")
                return false;

            var account = new UserAccount
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Role = role
            };

            account.PasswordHash =
                hasher.HashPassword(account, password);

            return users.TryAdd(account.Email, account);
        }

        public UserAccount? Login(
    string email,
    string password,
    string role)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            if (!users.TryGetValue(email.Trim(), out var account))
                return null;

            if (!string.Equals(
                account.Role,
                role,
                StringComparison.OrdinalIgnoreCase))
                return null;

            var result = hasher.VerifyHashedPassword(
                account,
                account.PasswordHash,
                password);

            return result == PasswordVerificationResult.Failed
                ? null
                : account;
        }

        public UserAccount? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            users.TryGetValue(email.Trim(), out var account);

            return account;
        }
    }
}
