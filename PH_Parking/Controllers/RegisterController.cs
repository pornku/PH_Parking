using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PH_Parking.Data;
using PH_Parking.ViewModels;

namespace PH_Parking.Controllers
{
    public class RegisterController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RegisterController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users.Where(p => p.Email != "admin@example.com").ToList();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string searchString)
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

            return View(result);
        }

        // GET: Registers/Delete/5
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var register = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (register == null)
            {
                return NotFound();
            }

            return View(register);
        }

        // POST: Registers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var register = await _context.Users.FindAsync(id);
            _context.Users.Remove(register);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegisterExists(string id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
