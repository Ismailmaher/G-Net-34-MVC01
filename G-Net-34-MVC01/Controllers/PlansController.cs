using G_Net_34_MVC01.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G_Net_34_MVC01.Controllers
{
    public class PlansController(GYMDbContext _Context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var Plans = await _Context.Plans.ToListAsync();
            return View(Plans);
        }
        public async Task<IActionResult> Details(int id)
        {
            var Plans = await _Context.Plans.FirstOrDefaultAsync(p => p.Id == id);
            if (Plans == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(Plans);
        }
    }
}
