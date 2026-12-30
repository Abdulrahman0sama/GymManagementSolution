using System.Diagnostics;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IAnalyticsService analyticsService, ILogger<HomeController> logger)
        {
            _analyticsService = analyticsService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var analytics = await _analyticsService.GetAnalyticsAsync(ct);
            return View(analytics);
        }

        public IActionResult Privacy()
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
