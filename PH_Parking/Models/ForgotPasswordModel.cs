using System.ComponentModel.DataAnnotations;

namespace PH_Parking.Models
{
    public class ForgotPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
