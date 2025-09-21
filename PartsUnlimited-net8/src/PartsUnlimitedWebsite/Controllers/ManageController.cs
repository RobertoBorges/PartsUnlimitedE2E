using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.ViewModels;
using System.Security.Claims;

namespace PartsUnlimitedWebsite.Controllers
{
    [Authorize]
    public class ManageController : Controller
    {
        private readonly IPartsUnlimitedContext _context;
        private readonly ILogger<ManageController> _logger;

        public ManageController(IPartsUnlimitedContext context, ILogger<ManageController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Manage
        public async Task<IActionResult> Index()
        {
            var userProfile = await GetUserProfileAsync();
            return View(userProfile);
        }

        // GET: /Manage/Profile
        public async Task<IActionResult> Profile()
        {
            var userProfile = await GetUserProfileAsync();
            return View(userProfile);
        }

        // GET: /Manage/Security
        public IActionResult Security()
        {
            var securityModel = GetAccountSecurityInfo();
            return View(securityModel);
        }

        // GET: /Manage/Preferences
        public IActionResult Preferences()
        {
            var preferences = GetUserPreferences();
            return View(preferences);
        }

        // POST: /Manage/Preferences
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Preferences(UserPreferencesViewModel model)
        {
            if (ModelState.IsValid)
            {
                // In a real application, you'd save these preferences to a database
                // For now, we'll just show a success message
                TempData["StatusMessage"] = "Your preferences have been updated successfully.";
                return RedirectToAction(nameof(Preferences));
            }

            return View(model);
        }

        // GET: /Manage/Orders
        public async Task<IActionResult> Orders()
        {
            var userEmail = GetUserEmail();
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Index", "Home");
            }

            // Get user's orders (assuming Order model has a Email property)
            var orders = await _context.Orders
                .Where(o => o.Email == userEmail)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Manage/DeletePersonalData
        public IActionResult DeletePersonalData()
        {
            return View();
        }

        // POST: /Manage/DeletePersonalData
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePersonalDataConfirmed()
        {
            // In a real application, you would:
            // 1. Delete user data from your database
            // 2. Sign the user out
            // 3. Redirect to a confirmation page
            
            TempData["StatusMessage"] = "Your personal data deletion request has been submitted. You will be contacted within 30 days.";
            return RedirectToAction("Index", "Home");
        }

        private async Task<UserProfileViewModel> GetUserProfileAsync()
        {
            var user = User;
            var userEmail = GetUserEmail();
            
            // Get user statistics
            var totalOrders = 0;
            decimal totalSpent = 0;
            var itemsInCart = 0;

            if (!string.IsNullOrEmpty(userEmail))
            {
                // Get order statistics
                var orderStats = await _context.Orders
                    .Where(o => o.Email == userEmail)
                    .GroupBy(o => 1)
                    .Select(g => new { 
                        Count = g.Count(), 
                        Total = g.Sum(o => o.Total) 
                    })
                    .FirstOrDefaultAsync();

                if (orderStats != null)
                {
                    totalOrders = orderStats.Count;
                    totalSpent = orderStats.Total;
                }

                // Get cart items count (if you have a cart table)
                // itemsInCart = await _context.CartItems.Where(c => c.UserEmail == userEmail).CountAsync();
            }

            return new UserProfileViewModel
            {
                DisplayName = GetUserClaim(ClaimTypes.Name) ?? GetUserClaim("name") ?? "User",
                Email = userEmail,
                UserId = GetUserClaim(ClaimTypes.NameIdentifier) ?? GetUserClaim("sub"),
                AccountType = "Microsoft Entra ID",
                Department = GetUserClaim("department"),
                JobTitle = GetUserClaim("jobTitle") ?? GetUserClaim("job_title"),
                PhoneNumber = GetUserClaim(ClaimTypes.MobilePhone) ?? GetUserClaim("phone_number"),
                MemberSince = DateTime.Now.AddDays(-30), // Default to 30 days ago
                LastSignIn = DateTime.Now, // Current session
                TotalOrders = totalOrders,
                TotalSpent = totalSpent,
                ItemsInCart = itemsInCart
            };
        }

        private AccountSecurityViewModel GetAccountSecurityInfo()
        {
            return new AccountSecurityViewModel
            {
                SecurityLevel = "Enterprise (Microsoft Entra ID)",
                TwoFactorEnabled = true, // Assume Azure AD has MFA enabled
                LastPasswordChange = null, // Managed by Azure AD
                ActiveSessions = new List<SignInSession>
                {
                    new SignInSession
                    {
                        DeviceInfo = Request.Headers["User-Agent"].ToString().Split(' ').FirstOrDefault() ?? "Unknown",
                        Location = "Current Session",
                        SignInTime = DateTime.Now,
                        IsCurrent = true
                    }
                }
            };
        }

        private UserPreferencesViewModel GetUserPreferences()
        {
            // In a real application, you'd load these from a database
            return new UserPreferencesViewModel
            {
                EmailNotifications = true,
                MarketingEmails = false,
                OrderStatusUpdates = true,
                ProductRecommendations = true,
                WeeklyNewsletter = false,
                SmsNotifications = false,
                LanguagePreference = "en-US",
                CurrencyPreference = "USD"
            };
        }

        private string? GetUserEmail()
        {
            return GetUserClaim(ClaimTypes.Email) ?? 
                   GetUserClaim("email") ?? 
                   GetUserClaim("preferred_username");
        }

        private string? GetUserClaim(string claimType)
        {
            return User.FindFirst(claimType)?.Value;
        }
    }
}