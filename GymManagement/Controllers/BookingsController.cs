using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.BookingViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.PL.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _bookingService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _bookingService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForUpcomingSession(int id, CancellationToken ct)
        {
            var members = await _bookingService.GetMembersForUpcomingBySessionIdAsync(id, ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForOngoingSessions(int id, CancellationToken ct)
        {
            var members = await _bookingService.GetMembersForOngoingBySessionIdAsync(id, ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            ViewBag.SessionId = id;
            return View(new CreateBookingViewModel { SessionId = id });
        }

        [HttpPost]
        public async Task<IActionResult> Create(int id, CreateBookingViewModel model, CancellationToken ct)
        {
            model.SessionId = id;

            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

            var result = await _bookingService.CreateBookingAsync(model, ct);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "Booking created successfully";
                return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await PopulateDropDownsAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Attended(int memberId, int sessionId, CancellationToken ct)
        {
            var result = await _bookingService.MarkAttendedAsync(memberId, sessionId, ct);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Marked as attended successfully";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, int sessionId, CancellationToken ct)
        {
            var result = await _bookingService.CancelBookingAsync(memberId, sessionId, ct);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Booking cancelled successfully";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = sessionId });
        }
    }
}
