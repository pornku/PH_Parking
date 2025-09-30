using System.ComponentModel.DataAnnotations;

namespace PH_Parking.ViewModels
{
    public class StartDateViewModel
    {
        [Required]
        public string SelectDate { get; set; }
    }
}
