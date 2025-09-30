using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PH_Parking.Models
{
    public class RegistrationSlot
    {
        [Required]
        public int SlotId { get; set; }

        [Required]
        public string ApplicationUserId { get; set; }

        [Required]
        public string Status { get; set; }


        [ForeignKey(nameof(SlotId))]
        public Slot Slot { get; set; }

        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; }
    }
}
