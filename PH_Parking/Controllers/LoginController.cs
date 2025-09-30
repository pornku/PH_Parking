using Microsoft.AspNetCore.Mvc;

namespace PH_Parking.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Log()
        {
            return View();
        }
    }
}
