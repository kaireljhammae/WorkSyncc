using Microsoft.AspNetCore.Authorization;
using WorkSync.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WorkSync.Services;

namespace WorkSync.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserStore _userStore;
        private readonly IWebHostEnvironment _environment;

        private WorkSync.Models.UserAccount? GetCurrentUser()
        {
            string? email = User.FindFirst(
                System.Security.Claims.ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(email))
                return null;

            return _userStore.GetByEmail(email);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Index()
        {
            var user = GetCurrentUser();

            if (user == null)
                return RedirectToAction("Login");

            var model = new MyAccountViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                ContactNumber = user.ContactNumber,
                Department = user.Department,
                Position = user.Position,
                Role = user.Role,
                ProfilePicture = user.ProfilePicture
            };

            return View(model);
        }

        [Authorize]
        [HttpGet]
        public IActionResult EditProfile()
        {
            var user = GetCurrentUser();

            if (user == null)
                return RedirectToAction("Login");

            var model = new MyAccountViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                ContactNumber = user.ContactNumber,
                Department = user.Department,
                Position = user.Position,
                Role = user.Role,
                ProfilePicture = user.ProfilePicture
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(MyAccountViewModel model)
        {
            var user = GetCurrentUser();

            if (user == null)
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                model.Email = user.Email;
                model.Role = user.Role;
                model.ProfilePicture = user.ProfilePicture;

                return View(model);
            }

            // Update editable profile information.
            user.FullName = model.FullName.Trim();
            user.ContactNumber = model.ContactNumber?.Trim() ?? "";
            user.Department = model.Department?.Trim() ?? "";
            user.Position = model.Position?.Trim() ?? "";

            // Refresh the login information.
            var claims = new List<System.Security.Claims.Claim>
    {
        new(
            System.Security.Claims.ClaimTypes.Name,
            user.FullName
        ),
        new(
            System.Security.Claims.ClaimTypes.Email,
            user.Email
        ),
        new(
            System.Security.Claims.ClaimTypes.Role,
            user.Role
        )
    };

            var identity = new System.Security.Claims.ClaimsIdentity(
                claims,
                Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new System.Security.Claims.ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            TempData["SuccessMessage"] = "Your profile has been updated successfully!";

            return RedirectToAction("Index");
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadProfilePicture(IFormFile profilePicture)
        {
            var user = GetCurrentUser();

            if (user == null)
                return RedirectToAction("Login");

            if (profilePicture == null || profilePicture.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select an image.";
                return RedirectToAction("Index");
            }

            // Maximum file size: 5 MB
            if (profilePicture.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "Image must not exceed 5 MB.";
                return RedirectToAction("Index");
            }

            // Allow only common image formats.
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                TempData["ErrorMessage"] = "Only JPG, PNG, and WEBP images are allowed.";
                return RedirectToAction("Index");
            }

            string uploadFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles"
            );

            Directory.CreateDirectory(uploadFolder);

            // Generate a unique filename instead of trusting the uploaded filename.
            string fileName = $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await profilePicture.CopyToAsync(stream);
            }

            // Save the new picture path to the account.
            user.ProfilePicture = $"/uploads/profiles/{fileName}";

            TempData["SuccessMessage"] = "Profile picture uploaded successfully!";

            return RedirectToAction("Index");
        }


        public AccountController(UserStore userStore, IWebHostEnvironment environment)
        {
            _userStore = userStore;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Role()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login(string role = "Employee")
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email,
            string password,
            string role)
        {
            if (role != "Employee" && role != "Manager")
            {
                ViewBag.Role = "Employee";
                ViewBag.Error = "Invalid account type.";
                return View();
            }

            var user = _userStore.Login(email, password, role);

            if (user == null)
            {
                ViewBag.Role = role;
                ViewBag.Error =
                    "Incorrect email, password, or account type.";

                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (user.Role == "Manager")
                return RedirectToAction("Index", "Manager");

            return RedirectToAction("Index", "Employee");
        }

        [HttpGet]
        public IActionResult Signup(string role = "Employee")
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Signup(
            string fullName,
            string email,
            string password,
            string confirmPassword,
            string role)
        {
            if (role != "Employee" && role != "Manager")
                role = "Employee";

            ViewBag.Role = role;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please complete all fields.";
                return View();
            }

            if (password.Length < 8)
            {
                ViewBag.Error =
                    "Password must contain at least 8 characters.";

                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            bool registered = _userStore.Register(
                fullName,
                email,
                password,
                role
            );

            if (!registered)
            {
                ViewBag.Error =
                    "This email is already registered.";

                return View();
            }

            TempData["Success"] =
                "Account created successfully. You can now sign in.";

            return RedirectToAction("Login", new { role = role });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }
    }
}
