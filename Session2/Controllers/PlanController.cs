using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session2.Contexts;

namespace Session2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbcontext = new GymDbContext();
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await dbcontext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
