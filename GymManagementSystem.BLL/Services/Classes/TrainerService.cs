using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.TrainerViewModel;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TrainerService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trianers = await _unitOfWork.GetRepository<Trainer>().GetAllAysnc(ct:ct);
            if (!trianers.Any()) return [];
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trianers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(trainerId, ct);
            if (trainer == null) return null;
            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _unitOfWork.GetRepository<Trainer>().AnyAysnc(t => t.Phone == model.Phone))
                return Result.Fail("Phone number already exists");
            if (await _unitOfWork.GetRepository<Trainer>().AnyAysnc(t => t.Email == model.Email))
                return Result.Fail("Email already exists");
            var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(model);

                _unitOfWork.GetRepository<Trainer>().Add(trainer);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to create trainer");
                
            
        }
        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(trainerId, ct);
            if (trainer == null)
                return null;
            else
                return _mapper.Map<TrainerToUpdateViewModel>(trainer);
            
            
        }

        public async Task<Result> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(trainerId, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            if (await _unitOfWork.GetRepository<Trainer>().AnyAysnc(t => t.Email == model.Email && t.Id != trainerId, ct))
                return Result.Fail("Email already exists");
            if (await _unitOfWork.GetRepository<Trainer>().AnyAysnc(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return Result.Fail("Phone number already exists");

            _mapper.Map(model , trainer);
            trainer.UpdatedAt = DateTime.Now;

                _unitOfWork.GetRepository<Trainer>().Update(trainer);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to update trainer details");
        }
        public async Task<Result> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(trainerId, ct);
            if (trainer is null) return Result.NotFound("Trainer not found");

            var hasFutureSessions = await _unitOfWork.GetRepository<Session>().AnyAysnc(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now);
            if (hasFutureSessions)
                return Result.Fail("Cannot remove trainer with future sessions");       
                _unitOfWork.GetRepository<Trainer>().Delete(trainer);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to remove trainer");

        }
    }
}
