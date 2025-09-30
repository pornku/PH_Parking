using EmailService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using PH_Parking.Data;
using PH_Parking.Models;
using PH_Parking.ViewModels;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace PH_Parking.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        public IActionResult Index()
        {
            var date = _context.DateSettings.Find(1);

            CultureInfo culture = new CultureInfo("th-TH");
            var d = Convert.ToDateTime(date.Value, culture);

            var y = Convert.ToInt32(d.ToString("yyyy", new CultureInfo("th-TH")));
            var year = y < 2500 ? (y + 543) : y;

            ViewData["StartDate"] = date.Value;
            ViewData["StartDateString"] = string.Format("( วันที่ {0} {1} {2} เวลา {3} - 12:00 )", d.Day, d.ToString("MMMM", new CultureInfo("th-TH")), year, d.ToString("HH:mm"));

            if (date != null)
            {
                ViewData["Value"] = date.Value;
                ViewData["ValueBetween"] = date.ValueBetween;
                ViewData["Year"] = date.Year;
                ViewData["RoundYear"] = date.RoundYear;
                ViewData["RegisterDate"] = date.RegisterDate;
                ViewData["PayDate"] = date.PayDate;
                ViewData["Description"] = date.Description;
                ViewData["CheckRegister"] = DateTime.Now >= date.StartDate && DateTime.Now < date.EndDate ? "True" : "False";
            }

            return View();
        }

        public IActionResult Register()
        {
            var result = _context.Users.Where(p => p.Email != "admin@example.com").ToList();
            List<FinanceViewModel> ls = new List<FinanceViewModel>();
            foreach (var item in result.OrderBy(p => p.CreateTime))
            {
                var slot = _context.RegistrationSlots.Include("Slot").SingleOrDefault(p => p.ApplicationUserId == item.Id);
                var it = new FinanceViewModel
                {
                    Name = item.Name,
                    CarNumber = item.CarNumber,
                    Slot = slot != null ? slot.Slot.Name : "",
                    Phone = item.Phone,
                    Email = item.Email,
                    ApplicationUserId = item.Id,
                    SlotId = slot != null ? slot.SlotId : 0,
                    check = true,
                };
                ls.Add(it);
            }
            ViewData["ls"] = ls;

            var datesetting = _context.DateSettings.Find(1);
            if(datesetting != null)
            {
                ViewData["Value"] = datesetting.Value;
                ViewData["ValueBetween"] = datesetting.ValueBetween;
                ViewData["Year"] = datesetting.Year;
                ViewData["RoundYear"] = datesetting.RoundYear;
                ViewData["RegisterDate"] = datesetting.RegisterDate;
                ViewData["PayDate"] = datesetting.PayDate;
                ViewData["Description"] = datesetting.Description;
                ViewData["CheckRegister"] = DateTime.Now >= datesetting.StartDate && DateTime.Now < datesetting.EndDate ? "True" : "False";
            }

            return View();
        }

        public IActionResult Plan()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            var date = await _context.DateSettings.FindAsync(1);


            var result = _context.Users.Where(p => p.Email != "admin@example.com").ToList();
            List<FinanceViewModel> ls = new List<FinanceViewModel>();
            foreach (var item in result.OrderBy(p => p.CreateTime))
            {
                var slot = _context.RegistrationSlots.Include("Slot").SingleOrDefault(p => p.ApplicationUserId == item.Id);
                var it = new FinanceViewModel
                {
                    Name = item.Name,
                    CarNumber = item.CarNumber,
                    Slot = slot != null ? slot.Slot.Name : "",
                    Phone = item.Phone,
                    Email = item.Email,
                    ApplicationUserId = item.Id,
                    SlotId = slot != null ? slot.SlotId : 0,
                    check = true,
                    
                };
                ls.Add(it);
            }
            ViewData["ls"] = ls;

            if (!ModelState.IsValid)
            {
                if (date != null)
                {
                    ViewData["Value"] = date.Value;
                    ViewData["ValueBetween"] = date.ValueBetween;
                    ViewData["Year"] = date.Year;
                    ViewData["RoundYear"] = date.RoundYear;
                    ViewData["RegisterDate"] = date.RegisterDate;
                    ViewData["PayDate"] = date.PayDate;
                    ViewData["Description"] = date.Description;
                    ViewData["CheckRegister"] = DateTime.Now >= date.StartDate && DateTime.Now < date.EndDate ? "True" : "False";
                }
                return View(vm);
            }

            var find = await _userManager.FindByEmailAsync(vm.Email);
            if (find == null)
            {
                var user = new ApplicationUser
                {
                    Email = vm.Email,
                    UserName = vm.Email,
                    EmailConfirmed = true,

                    Name = vm.Name,
                    CarNumber = vm.CarNumber,
                    Phone = vm.Phone,
                    CreateTime = DateTime.Now,
                };


                var result2 = await _userManager.CreateAsync(user, vm.Password);
                if (result2.Succeeded)
                {
                    CultureInfo culture = new CultureInfo("th-TH");
                    var d = Convert.ToDateTime(date.Value, culture);

                    var y = Convert.ToInt32(d.ToString("yyyy", new CultureInfo("th-TH")));
                    var year = y < 2500 ? (y + 543) : y;

                    var startDateString = string.Format("วันที่ {0} {1} {2} เวลา {3} ", d.Day, d.ToString("MMMM", new CultureInfo("th-TH")), year, d.ToString("HH:mm"));
                    var str = "ผลการลงทะเบียน จองที่จอดรถคณะสาธารณสุขศาสตร์ มหาวิทยาลัยขอนแก่น " + date.Year;

                    var htmlBody2 = "<p style=\"color: black\">ท่านลงทะเบียนจับสลากที่จอดรถยนต์เรียบร้อยแล้ว</p>" +
                    "สามารถเข้าระบบเพื่อจับสลากได้ใน " + startDateString +
                    "<a target=\"_blank\" href=\"https://phkkudc.kku.ac.th/parking/home/random\">โปรดคลิกเพื่อจับสลากที่จอดรถ</a>";

                    var message = new Message(new string[] { user.Email }, str, htmlBody2, null, true);
                    await _emailSender.SendEmailAsync(message);


                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index");
                }
                foreach (var error in result2.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                if (date != null)
                {
                    ViewData["Value"] = date.Value;
                    ViewData["ValueBetween"] = date.ValueBetween;
                    ViewData["Year"] = date.Year;
                    ViewData["RoundYear"] = date.RoundYear;
                    ViewData["RegisterDate"] = date.RegisterDate;
                    ViewData["PayDate"] = date.PayDate;
                    ViewData["Description"] = date.Description;
                    ViewData["CheckRegister"] = DateTime.Now >= date.StartDate && DateTime.Now < date.EndDate ? "True" : "False";
                }
                return View(vm);
            }

            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> Random()
        {
            var date = await _context.DateSettings.FindAsync(1);

            var result = _context.Users.Where(p => p.Email != "admin@example.com").ToList();
            List<FinanceViewModel> ls = new List<FinanceViewModel>();
            foreach (var item in result.OrderBy(p => p.CreateTime))
            {
                var slot = _context.RegistrationSlots.Include("Slot").SingleOrDefault(p => p.ApplicationUserId == item.Id);
                var it = new FinanceViewModel
                {
                    Name = item.Name,
                    CarNumber = item.CarNumber,
                    Slot = slot != null ? slot.Slot.Name : "",
                    Phone = item.Phone,
                    Email = item.Email,

                    ApplicationUserId = item.Id,
                    SlotId = slot != null ? slot.SlotId : 0,
                    check = true,
                };
                ls.Add(it);
            }
            ViewData["ls"] = ls;

            var user = _context.Users.SingleOrDefault(p => p.Email == User.Identity.Name);

            ViewData["User"] = user != null ? user.Name : "-";
            ViewData["CarNumber"] = user != null ? user.CarNumber : "-";

            CultureInfo culture = new CultureInfo("th-TH");
            var d = Convert.ToDateTime(date.Value, culture);

            var y = Convert.ToInt32(d.ToString("yyyy", new CultureInfo("th-TH")));
            var year = y < 2500 ? (y + 543) : y;
            
            ViewData["StartDate"] = date.Value;
            ViewData["StartDateString"] = string.Format("( วันที่ {0} {1} {2} เวลา {3} - 12:00 )", d.Day, d.ToString("MMMM", new CultureInfo("th-TH")), year, d.ToString("HH:mm"));
            return View();
        }

        
        public IActionResult Index2()
        {
            return View();
        }

        public IActionResult Index3()
        {
            return View();
        }

        [Authorize]
        public IActionResult Index4()
        {
            return View();
        }

        public JsonResult AjaxMethod()
        {
            System.Threading.Thread.Sleep(3000);
            return Json(new { Status = "success", Time = DateTime.Now.ToString() });
        }

        public JsonResult Redi()
        {            
            return Json(new { redirectToUrl = Url.Action("Result", "Home") });
        }

        public JsonResult Redi2()
        {
            return Json(new { redirectToUrl = Url.Action("Random", "Home") });
        }

        public IActionResult Result2()
        {
            return View();
        }

        [Authorize]
        public IActionResult Result()
        {
            var slots = _context.Slots.Where(p => p.IsCheck == false).ToList();
            var user = _context.Users.SingleOrDefault(p => p.Email == User.Identity.Name);
            var find = _context.RegistrationSlots.Where(p => p.ApplicationUserId == user.Id);

            if(find.Any())
            {
                return RedirectToAction(nameof(Success));
            }

            if(slots.Count > 0)
            {
                Random rnd = new Random();
                int r = rnd.Next(slots.Count());

                var slot = _context.Slots.Find(slots[r].Id);
                slot.IsCheck = true;

                var reg = new RegistrationSlot
                {
                    SlotId = slot.Id,
                    ApplicationUserId = user.Id,
                    Status = "ยังไม่ได้ชำระเงิน",                   
                };                

                try
                {
                    _context.Add(reg);
                    _context.Update(slot);
                    _context.SaveChanges();

                    return RedirectToAction(nameof(Success));
                }
                catch (Exception)
                {
                    return RedirectToAction(nameof(Random));
                }
            }
            else
            {
                return RedirectToAction(nameof(Full));
            }            
        }

        [Authorize]
        public IActionResult Success()
        {
            var user = _context.Users.SingleOrDefault(p => p.Email == User.Identity.Name);
            var find = _context.RegistrationSlots
                .Include("ApplicationUser")
                .Include("Slot")
                .SingleOrDefault(p => p.ApplicationUserId == user.Id);

            var datesetting = _context.DateSettings.Find(1);
            if (datesetting != null)
            {
                ViewData["Value"] = datesetting.Value;
                ViewData["ValueBetween"] = datesetting.ValueBetween;
                ViewData["Year"] = datesetting.Year;
                ViewData["RoundYear"] = datesetting.RoundYear;
                ViewData["RegisterDate"] = datesetting.RegisterDate;
                ViewData["PayDate"] = datesetting.PayDate;
                ViewData["Description"] = datesetting.Description;
                ViewData["CheckRegister"] = DateTime.Now >= datesetting.StartDate && DateTime.Now < datesetting.EndDate ? "True" : "False";
            }

            var str = "ผลการจับสลากที่จอดรถคณะสาธารณสุขศาสตร์ มหาวิทยาลัยขอนแก่น " + datesetting.Year;
            var htmlBody2 = "<p style=\"color: black\">ผลการจับสลากที่จอดรถยนต์เรียบร้อยแล้ว</p>" +

                 "<table class=\"table table-bordered\">" +
                    "<tbody>" +
                        "<tr>" +
                            "<td align =\"right\"><h3> ชื่อ - สกุล  :  </h3></td>" +
                            "<td><h3>" +
                            find.ApplicationUser.Name
                            + "</h3></td>" +
                        "</tr>" +
                        "<tr>" +
                            "<td align =\"right\"><h3> ทะเบียนรถ  :  </h3></td>" +
                            "<td><h3>" +
                            find.ApplicationUser.CarNumber
                            + "</h3></td>" +
                        "</tr>" +
                        "<tr>" +
                            "<td align =\"right\"><h3> ช่องจอดที่ได้  :  </h3></td>" +
                            "<td><h3>" +
                            find.Slot.Name
                            + "</h3></td>" +
                        "</tr>" +
                        "<tr>" +
                            "<td align =\"right\"><h3> ราคา  :   </h3></td>" +
                            "<td><h3>" +
                            find.Slot.Price +
                            " บาท" +
                            "</h3></td>" +
                        "</tr>" +
                    "</tbody>" +
                "</table>" +

                "<div class=\"text-center\">" +
                    "<h5>โปรดติดต่อการเงินเพื่อชำระเงินได้ตั้งแต่วันที่ "+ datesetting.PayDate +" ที่คุณวีรินณ์ ขันธะติวงศ์ หน่วยการเงินและบัญชี งานบริหารทั่วไป</h5> " +
                "</div>";


            var message = new Message(new string[] { find.ApplicationUser.Email }, str, htmlBody2, null, true);
            _emailSender.SendEmail(message);

            return View(find);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        

        public IActionResult Full()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}