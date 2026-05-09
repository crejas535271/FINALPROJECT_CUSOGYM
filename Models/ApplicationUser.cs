using Microsoft.AspNetCore.Identity;

namespace CUSO_FinalProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
