using GymManagementSystem.BLL.Services.Attachment;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class MembersController : Controller
    {

        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MembersController(IMemberService memberService , IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }


        // GET BaseUrl/Memebers/Index
        // Index - list all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        #region Get Member Photo
        [HttpGet]
        public async Task<IActionResult> Picture(int id)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id);
            if (member == null || String.IsNullOrWhiteSpace(member.Photo))
                return NotFound();
            var result = _attachmentService.GetFile(member.Photo , "MembersPhoto");
            if (result == null) return NotFound();
            return File(result.Value.stream , result.Value.contentType);

        }
        #endregion

        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            // Get member by id 
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            // check member is null => return index with message
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        public async Task<IActionResult> HealthRecordDetails(int id , CancellationToken ct)
        {
            var result = await  _memberService.GetMemberHealthRecordAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #region Create Member
        
        [HttpGet]
        public IActionResult Create()=> View();

        // POST BaseUrl/Members/Create {Member}
        // CreateMember - SubmitForm
        
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
            var result = await _memberService.CreateMemberAsync(model , ct);
            if (result.success)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = result.error;

            return View(nameof(Create), model);

        }
        #endregion

        #region Edit Member
        [HttpGet]
        public async Task<IActionResult> EditMember(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Is Not Fount";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember([FromRoute] int id , MemberToUpdateViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (result.success)
                TempData["SuccessMessage"] = "Member Update Successfully";
            else
                TempData["ErrorMessage"] = result.error;

            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Delete Member
        // GET BaseUrl/Members/Delete/{id}
        // Delete - show delete confirmation page
        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // POST BaseUrl/Members/DeleteConfirmed/{id}
        // DeleteConfirmed - perform the deletion
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id , CancellationToken ct)
        {
           var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result.success)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                TempData["ErrorMessage"] = result.error;

                return RedirectToAction(nameof(Index));

        }

        #endregion
    }
}
