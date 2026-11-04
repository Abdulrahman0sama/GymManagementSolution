using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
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

            var result= await _memberService.CreateMemberAsync(model,ct);

            if(result)
                TempData["SuccessMessage"] = "Member created successfully";
            else
                TempData["ErrorMessage"] = "Failed to create member";

            return RedirectToAction(nameof(Index));
        }
        #endregion


    }
}
