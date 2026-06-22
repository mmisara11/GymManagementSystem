using AutoMapper;
using GymManagementSystem.BLL.Common;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAysnc(ct:ct);
            if (!plans.Any()) return [];
           return _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAysnc(planId, ct);
            if (plan == null)
                return null;
            else
                return _mapper.Map<PlanViewModel>(plan);

        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAysnc(id, ct);
            if (plan == null || !plan.IsActive) return null;
            if (await HasActiveMembershipAsync(id, ct))
                return null;
            else
                return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<Result> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAysnc(id, ct);
            if (plan is null) return Result.NotFound("Plan not found");

            if (plan.IsActive && await HasActiveMembershipAsync(id, ct))
                return Result.Fail("Cannot deactivate plan with active memberships");

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

                _unitOfWork.GetRepository<Plan>().Update(plan);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to update plan activation status");
        }

        public async Task<Result> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAysnc(id, ct);
            if (plan is null) return Result.NotFound("Plan not found");
            if (await HasActiveMembershipAsync(id, ct))
                return Result.Fail("Cannot update plan with active memberships");

            _mapper.Map(model, plan);
            plan.UpdatedAt = DateTime.Now;

                _unitOfWork.GetRepository<Plan>().Update(plan);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to update plan");

        }


        #region Helper Method
        private async Task<bool> HasActiveMembershipAsync(int planId, CancellationToken ct)
        {
            return await _unitOfWork.GetRepository<Membership>().AnyAysnc(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
        #endregion

    }
}
