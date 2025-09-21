using System.ComponentModel.DataAnnotations;

namespace PartsUnlimitedWebsite.ViewModels
{
    public class UserProfileViewModel
    {
        [Display(Name = "Display Name")]
        public string? DisplayName { get; set; }

        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        [Display(Name = "User ID")]
        public string? UserId { get; set; }

        [Display(Name = "Account Type")]
        public string? AccountType { get; set; }

        [Display(Name = "Last Sign In")]
        public DateTime? LastSignIn { get; set; }

        [Display(Name = "Member Since")]
        public DateTime? MemberSince { get; set; }

        [Display(Name = "Department")]
        public string? Department { get; set; }

        [Display(Name = "Job Title")]
        public string? JobTitle { get; set; }

        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        // User preferences
        [Display(Name = "Email Notifications")]
        public bool EmailNotifications { get; set; } = true;

        [Display(Name = "Marketing Emails")]
        public bool MarketingEmails { get; set; } = false;

        [Display(Name = "Order Status Updates")]
        public bool OrderStatusUpdates { get; set; } = true;

        // Statistics
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public int ItemsInCart { get; set; }
    }

    public class AccountSecurityViewModel
    {
        [Display(Name = "Account Security")]
        public string SecurityLevel { get; set; } = "Standard";

        [Display(Name = "Two-Factor Authentication")]
        public bool TwoFactorEnabled { get; set; }

        [Display(Name = "Last Password Change")]
        public DateTime? LastPasswordChange { get; set; }

        [Display(Name = "Sign-in Sessions")]
        public List<SignInSession> ActiveSessions { get; set; } = new();
    }

    public class SignInSession
    {
        public string? DeviceInfo { get; set; }
        public string? Location { get; set; }
        public DateTime SignInTime { get; set; }
        public bool IsCurrent { get; set; }
    }

    public class UserPreferencesViewModel
    {
        [Display(Name = "Email Notifications")]
        public bool EmailNotifications { get; set; } = true;

        [Display(Name = "Marketing Communications")]
        public bool MarketingEmails { get; set; } = false;

        [Display(Name = "Order Status Updates")]
        public bool OrderStatusUpdates { get; set; } = true;

        [Display(Name = "Product Recommendations")]
        public bool ProductRecommendations { get; set; } = true;

        [Display(Name = "Weekly Newsletter")]
        public bool WeeklyNewsletter { get; set; } = false;

        [Display(Name = "SMS Notifications")]
        public bool SmsNotifications { get; set; } = false;

        [Display(Name = "Language Preference")]
        public string LanguagePreference { get; set; } = "en-US";

        [Display(Name = "Currency Preference")]
        public string CurrencyPreference { get; set; } = "USD";
    }
}