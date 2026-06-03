using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class MembersController : Controller
    {

        private readonly IMemberService _memberService;
        
        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }


        // GET BaseUrl/Memebers/Index
        // Index - list all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        #region Create Member
        // GET BaseUrl/Members/Create
        // Create - show empty form
        [HttpGet]
        public IActionResult Create()=> View();

        // POST BaseUrl/Members/Create {Member}
        // CreateMember - SubmitForm
        
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
            var result = await _memberService.CreateMemberAsync(model , ct);
            if (result)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = "Failed to Create Member";

            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}
