using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PH_Parking.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string CarNumber { get; set; }

        public string Phone { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
