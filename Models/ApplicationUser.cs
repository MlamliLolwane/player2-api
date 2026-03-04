using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Player2.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation property
        public ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}
