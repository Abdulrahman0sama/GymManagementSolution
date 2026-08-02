using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository planRepository;

        //private readonly GymDbContext dbContext;
        //private readonly IPlanRepository planRepository=new PlanRepository();

        public PlansController(IPlanRepository planRepository)
        {
            this.planRepository = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var  plans = await planRepository.GetAllPlansAsync(ct: ct);
            return View(plans);
        }

        public async Task< IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetPlanByIdAsync(id, ct: ct);
            if (plan==null)
            {
                return RedirectToAction(nameof(Index));

            }
            else
            {
                return View (plan);
            }
        }
    }
}
