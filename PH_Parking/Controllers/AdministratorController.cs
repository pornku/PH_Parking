using EmailService;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using PH_Parking.Data;
using PH_Parking.Models;
using PH_Parking.ViewModels;
using System.Globalization;

namespace PH_Parking.Controllers
{ 
    public class AdministratorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;
        public AdministratorController(ApplicationDbContext context, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        public IActionResult ReSendEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReSendEmail(string dat)
        {
            var date = await _context.DateSettings.FindAsync(1);
            var result = await _context.Users.Where(p => p.Email != "admin@example.com").ToListAsync();
            foreach (var item in result)
            {
                CultureInfo culture = new CultureInfo("th-TH");
                var d = Convert.ToDateTime(date.Value, culture);

                var y = Convert.ToInt32(d.ToString("yyyy", new CultureInfo("th-TH")));
                var year = y < 2500 ? (y + 543) : y;

                var startDateString = string.Format("วันที่ {0} {1} {2} เวลา {3} - 12:00", d.Day, d.ToString("MMMM", new CultureInfo("th-TH")), year, d.ToString("HH:mm"));
                var str = "ขอส่ง link จับสลากที่จอดรถคณะสาธารณสุขศาสตร์ มหาวิทยาลัยขอนแก่น "+ date.Year;

                var htmlBody2 = "<p style=\"color: black\">ตามที่ท่านได้ลงทะเบียนจับสลากที่จอดรถยนต์ไว้แล้ว</p>" +
                "ท่านสามารถเข้าระบบเพื่อจับสลากได้ใน " + startDateString +
                "<a target=\"_blank\" href=\"https://phkkudc.kku.ac.th/parking/home/random\">โปรดคลิกเพื่อจับสลากที่จอดรถ</a>" +
                "<br />" +
                "<p style=\"color: black\">ในกรณีที่ท่านลืมรหัสผ่าน ให้คลิกลิงค์ <b>ลืมรหัสผ่าน</b> ที่หน้าเข้าสู่ระบบเพื่อกำหนดรหัสผ่านใหม่หรือติดต่อนายพรศักดิ์ กุลมินทร์ โทร.42898 มือถือ 0833639372</p>";

                var message = new Message(new string[] { item.Email }, str, htmlBody2, null, true);
                await _emailSender.SendEmailAsync(message);
            }

            return View();
        }

        public IActionResult ReSendPay()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReSendPay(string dat)
        {
            var date = await _context.DateSettings.FindAsync(1);

            var result = _context.RegistrationSlots
                .Include("ApplicationUser")
                .Include("Slot");//.Where(p => p.SlotId == 1);

            var str = "ขอแจ้งชำระเงินผลการจับสลากที่จอดรถคณะสาธารณสุขศาสตร์ มหาวิทยาลัยขอนแก่น " + date.Year;
            foreach (var item in result)
            {                                                 
                var htmlBody2 = "<p style=\"color: black\">ผลการจับสลากที่จอดรถยนต์เรียบร้อยแล้ว</p>" +
                     "<table style=\"border: 1px solid black\">" +
                        "<tbody>" +
                            "<tr>" +
                                "<td style=\"border: 1px solid black\" align =\"right\"><p style=\"color: black\"> ชื่อ - สกุล  :  </p></td>" +
                                "<td style=\"border: 1px solid black\"><p style=\"color: black\">" +
                                item.ApplicationUser.Name
                                + "</p></td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td style=\"border: 1px solid black\" align =\"right\"><p style=\"color: black\"> ทะเบียนรถ  :  </p></td>" +
                                "<td style=\"border: 1px solid black\"><p style=\"color: black\">" +
                                item.ApplicationUser.CarNumber
                                + "</p></td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td style=\"border: 1px solid black\" align =\"right\"><p style=\"color: black\"> ช่องจอดที่ได้  :  </p></td>" +
                                "<td style=\"border: 1px solid black\"><p style=\"color: black\">" +
                                item.Slot.Name
                                + "</p></td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td style=\"border: 1px solid black\" align =\"right\"><p style=\"color: black\"> ราคา  :   </p></td>" +
                                "<td style=\"border: 1px solid black\"><p style=\"color: black\">" +
                                item.Slot.Price +
                                " บาท" +
                                "</p></td>" +
                            "</tr>" +
                        "</tbody>" +
                    "</table>" +

                    "<div class=\"text-center\">" +
                        "<h5>โปรดติดต่อการเงินเพื่อชำระเงินได้ตั้งแต่วันที่ "+ date.Year +" ที่คุณวีรินณ์ ขันธะติวงศ์ หน่วยการเงินและบัญชี งานบริหารทั่วไป</h5> " +
                    "</div>";

                var message = new Message(new string[] { item.ApplicationUser.Email }, str, htmlBody2, null, true);
                await _emailSender.SendEmailAsync(message);
            }

            

            return View();
        }

        public async Task<IActionResult> Finance()
        {
            var result = await _context.Users.Where(p => p.Email != "admin@example.com").ToListAsync();

            List<FinanceViewModel> ls = new List<FinanceViewModel>();
            foreach (var item in result.OrderBy(p => p.CreateTime))
            {
                var slot = _context.RegistrationSlots.Include("Slot").SingleOrDefault(p => p.ApplicationUserId == item.Id);

                var it = new FinanceViewModel
                {
                    Name = item.Name,
                    CarNumber = item.CarNumber,
                    Slot = slot != null ? slot.Slot.Name : "-",
                    Phone = item.Phone,
                    Email = item.Email,

                    ApplicationUserId = item.Id,
                    SlotId = slot != null ? slot.SlotId : 0,
                    check = slot != null ? (slot.Status == "ยังไม่ได้ชำระเงิน" ? true : false) : true,
                };
                ls.Add(it);
            }

            return View(ls);
        }

        [HttpPost]
        public async Task<IActionResult> Finance(string searchString)
        {
            var result = await _context.Users.Where(p => p.Email != "admin@example.com").ToListAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                result = result
                            .Where(p => p.Name.Contains(searchString) ||
                            p.CarNumber.Contains(searchString) ||
                            p.Email.Contains(searchString) ||
                            p.Phone.Contains(searchString)
                            ).ToList();
            }
            ViewData["Search"] = searchString;

            List<FinanceViewModel> ls = new List<FinanceViewModel>();
            foreach (var item in result.OrderBy(p => p.CreateTime))
            {
                var slot = _context.RegistrationSlots.Include("Slot").SingleOrDefault(p => p.ApplicationUserId == item.Id);

                var it = new FinanceViewModel
                {
                    Name = item.Name,
                    CarNumber = item.CarNumber,
                    Slot = slot != null ? slot.Slot.Name : "-",
                    Phone = item.Phone,
                    Email = item.Email,

                    ApplicationUserId = item.Id,
                    SlotId = slot != null ? slot.SlotId : 0,
                    check = slot != null ? (slot.Status == "ยังไม่ได้ชำระเงิน" ? true : false) : true,
                };
                ls.Add(it);
            }

            return View(ls);
        }

        public async Task<IActionResult> Edit(int? slotid, string applicationUserId)
        {
            if (slotid == null)
            {
                return NotFound();
            }

            var register = await _context.RegistrationSlots
                .Include("Slot")
                .Include("ApplicationUser")
                .SingleOrDefaultAsync(p => p.SlotId == slotid && 
                p.ApplicationUserId == applicationUserId);

            if (register == null)
            {
                return NotFound();
            }
            return View(register);
        }

        // POST: Registers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int slotid, RegistrationSlot vm)
        {
            if (slotid != vm.SlotId)
            {
                return NotFound();
            }

            var register = await _context.RegistrationSlots
                .Include("Slot")
                .Include("ApplicationUser")
                .SingleOrDefaultAsync(p => p.SlotId == slotid &&
                p.ApplicationUserId == vm.ApplicationUserId);

            if (ModelState.IsValid)
            {
                try
                {
                    
                    register.Status = "ชำระเงินแล้ว";
                    _context.Update(register);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Finance));
            }
            return View(register);
        }

        public async Task<IActionResult> StartDate()
        {
            var date = await _context.DateSettings.FindAsync(1);

            var vm = new StartDateViewModel
            {
                SelectDate = date.Value,
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> StartDate(StartDateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var date = await _context.DateSettings.FindAsync(1);
                date.Value = vm.SelectDate;

                try
                {
                    _context.Update(date);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    throw;
                }
            }

                return View(vm);
        }

        public IActionResult Reset()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Reset(string str)
        {
            var regs = _context.RegistrationSlots.ToList();
            foreach (var item in regs)
            {
                _context.Remove(item);
            }

            var slots = _context.Slots.ToList();
            foreach (var item in slots)
            {
                item.IsCheck = false;
                _context.Update(item);
            }

            try
            {
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                return View();
                throw;
            }            
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordModel forgotPasswordModel)
        {
            if (!ModelState.IsValid)
                return View(forgotPasswordModel);

            var user = await _userManager.FindByEmailAsync(forgotPasswordModel.Email);
            if (user == null)
                return RedirectToAction(nameof(ForgotPasswordConfirmation));

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callback = Url.Action(nameof(ResetPassword), "Administrator", new { token, email = user.Email }, Request.Scheme);

            var htmlBody2 = "<p style=\"color: black\">ตามที่ท่านได้ลงทะเบียนจับสลากที่จอดรถยนต์ไว้แล้ว</p>" +
                "ท่านสามารถรีเซตรหัสผ่านได้ที่ " + "<a target=\"_blank\" href=\"" + callback +"\">รีเซตรหัสผ่าน</a>";

            var message = new Message(new string[] { user.Email }, "Reset password token", htmlBody2, null, true);
            await _emailSender.SendEmailAsync(message);

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            var model = new ResetPasswordModel { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel resetPasswordModel)
        {
            if (!ModelState.IsValid)
                return View(resetPasswordModel);

            var user = await _userManager.FindByEmailAsync(resetPasswordModel.Email);
            if (user == null)
                RedirectToAction(nameof(ResetPasswordConfirmation));

            var resetPassResult = await _userManager.ResetPasswordAsync(user, resetPasswordModel.Token, resetPasswordModel.Password);
            if (!resetPassResult.Succeeded)
            {
                foreach (var error in resetPassResult.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return View();
            }

            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
    }
}
