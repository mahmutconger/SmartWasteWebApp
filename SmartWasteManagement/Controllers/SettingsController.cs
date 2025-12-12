using Microsoft.AspNetCore.Mvc;
using SmartWasteManagement.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SmartWasteManagement.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SettingsController(ApplicationDbContext context) { _context = context; }

        public IActionResult UserPermissions()
        {
            return View(_context.Users.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(int userId, string newRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Role = newRole;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(UserPermissions));
        }

        public IActionResult General()
        {
            return View();
        }
    }
}