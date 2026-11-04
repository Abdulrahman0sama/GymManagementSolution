using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    public class PlansController : Controller
    {
        private readonly IGenericRepository<Plan> planRepository;

        //private readonly GymDbContext dbContext;
        //private readonly IPlanRepository planRepository=new PlanRepository();

        public PlansController(IGenericRepository<Plan> planRepository)
        {
            this.planRepository = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var  plans = await planRepository.GetAllAsync(ct: ct);
            return View(plans);
        }

        public async Task< IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id, ct: ct);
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
