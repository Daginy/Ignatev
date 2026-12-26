using Microsoft.AspNetCore.Identity;

namespace IgnatevUI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }
    }
}