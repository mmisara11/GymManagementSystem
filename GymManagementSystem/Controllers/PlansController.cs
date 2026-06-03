using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.DAL.Data.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.DAL.Data.Models;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        //private readonly GymDbContext dbContext;
        private readonly IGenericRepository<Plan> planRepository;
        public PlansController(IGenericRepository<Plan> repository)
        {
            planRepository = repository;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAysnc(ct: ct);
            return View(plans);
        }


       
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAysnc(id, ct);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            else
            return View(plan);
        }

       
    }
}
