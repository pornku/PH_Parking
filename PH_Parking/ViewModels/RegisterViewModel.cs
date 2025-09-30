using PH_Parking.Models;
using System.ComponentModel.DataAnnotations;

namespace PH_Parking.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "โปรดระบุ รหัสผ่านของท่าน !")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "รหัสผ่านและยืนยันรหัสผ่านไม่ตรงกัน.")]
        public string ConfirmPassword { get; set; }




        [Required(ErrorMessage = "โปรดระบุชื่อ-สกุลของท่าน !")]
        public string Name { get; set; }
        [Required(ErrorMessage = "โปรดระบุทะเบียนรถของท่าน !")]
        public string CarNumber { get; set; }
        public string Phone { get; set; }

    }
}
