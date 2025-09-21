using Microsoft.AspNetCore.Identity;

namespace PartsUnlimitedWebsite.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; }
    }
}