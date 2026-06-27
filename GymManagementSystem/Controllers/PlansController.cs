using GymManagementSystem.BLL.Services.Classes;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.PlanViewModels;
using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;
        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanByIdAsync(id, ct);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            else
                return View(plan);
        }

        #region Edit
        // GET BaseUrl/Plans/Edit {id}
        // show the form to edit the plan
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        // POST BaseUrl/Plans/Edit {id}
        // submit the form to update the plan
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (result.success)
            { 
                TempData["SuccessMessage"] = "Plan Update Succuessfully";
            }
            else
            {

                TempData["ErrorMessage"] = result.error;
            }

                return RedirectToAction(nameof(Index));
        }
        #endregion

        [HttpPost]
        public async Task<IActionResult> Activate(int id , CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result.success)
            {
                TempData["SusccessMessage"] = "Plan Status Changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
