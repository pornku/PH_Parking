using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PH_Parking.Models
{
    public class DateSetting
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Value { get; set; }


        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public string ValueBetween { get; set; }
        public string Year { get; set; }
        public string RoundYear { get; set; }
        public string RegisterDate { get; set; }
        public string PayDate { get; set; }
        public string Description { get; set; }


    }
}
