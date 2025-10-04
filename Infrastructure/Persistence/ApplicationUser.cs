using Microsoft.AspNetCore.Identity;

namespace course.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string Address { get; set; }

        public string Email { get; set; }

    }
}
