using Microsoft.AspNetCore.Identity;

namespace PolyDemo.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string FullName { get; set; }
    }
}
