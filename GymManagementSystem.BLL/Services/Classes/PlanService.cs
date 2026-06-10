using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.PlanViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<Membership> _membershipRepository;
        public PlanService(IGenericRepository<Plan> planRepository,
                           IGenericRepository<Membership> membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAysnc(ct:ct);
            if (!plans.Any()) return [];
           return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                PlanName = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAysnc(planId, ct);
            if (plan == null)
                return null;
            else
                return new PlanViewModel()
                {
                    Description = plan.Description,
                    DurationDays = plan.DurationDays,
                    IsActive = plan.IsActive,
                    PlanName = plan.Name,
                    Price = plan.Price
                };

        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAysnc(id, ct);
            if (plan == null || !plan.IsActive) return null;
            if (await HasActiveMembershipAsync(id, ct))
                return null;
            else
                return new UpdatePlanViewModel()
                {
                    PlanName = plan.Name,
                    Description = plan.Description,
                    DurationDays = plan.DurationDays,
                    Price = plan.Price
                };

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAysnc(id, ct);
            if (plan is null) return false;

            if (plan.IsActive && await HasActiveMembershipAsync(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAysnc(plan , ct);
            return result > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAysnc(id, ct);
            if (plan is null) return false;
            if (await HasActiveMembershipAsync(id, ct))
                return false;

            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAysnc(plan, ct);
            return result > 0;

        }


        #region Helper Method
        private async Task<bool> HasActiveMembershipAsync(int planId, CancellationToken ct)
        {
            return await _membershipRepository.AnyAysnc(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
        #endregion

    }
}
