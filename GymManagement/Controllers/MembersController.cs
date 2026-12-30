using GymManagement.BLL.Services.Attachments;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MembersController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        [HttpGet]
        public async Task<IActionResult> MemberPhoto(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo)) return NotFound();

            var result = _attachmentService.GetFile(member.Photo, "MembersPhoto");
            if (result is null) return NotFound();

            return File(result.Value.stream, result.Value.contentType);
        }
        //Get BaseURL/Members/Index
        //Index-> list all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members= await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }


        #region Create Member
        // Get BasURL/Members/Create
        // Create -> Show empty form
        [HttpGet]
        public IActionResult Create() => View();

        // Get BasURL/Members/Create {Member}
        // CreateMember -> submit form
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Member created successfully";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Member Details
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var healthRecord = await _memberService.GetHealthRecordByMemberIdAsync(id, ct);
            if (healthRecord is null)
            {
                TempData["ErrorMessage"] = "Health record not found";
                return RedirectToAction(nameof(Index));
            }
            return View(healthRecord);
        }
        #endregion

        #region Update Member
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Edit), model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Member updated successfully";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        public async Task<IActionResult> DeleteMember(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
