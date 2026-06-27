using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("EndDate Must Be After StaertDate");
            if (model.StartDate <= DateTime.Now) return Result.Validation("StartDate Must Be After Current Date");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity Must Be Between 1 And 25");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAysnc(model.CategoryId);
            if (category is null) return Result.NotFound("Category Not Found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var categorySpecialty);
            if (!isValid || trainer.Specialty != categorySpecialty) return Result.Validation("trainer Specialty Does Not Match Category Specialty");

            var session = _mapper.Map<CreateSessionViewModel , Session>(model);

            _unitOfWork.GetRepository<Session>().Add(session); // add local
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Session");
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategories(ct:ct);
            if (sessions == null || !sessions.Any()) return null;
            var mappedSessions = sessions.Select(s => new SessionViewModel()
            {
                Id = s.Id,
                CategoryName = s.Category.CategoryName,
                TrainerName = s.Trainer.Name,
                StartDate = s.StartDate,
                Capacity = s.Capacity,
                Description = s.Description,
                EndDate = s.EndDate,
              

            });
            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
                //N+1 Problem
            }
            return mappedSessions;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAysnc(ct:ct);
            if (categories == null) return [];
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
        }

        public async Task<Result<SessionViewModel>> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionByIdWithTrainerWithCategory(sessionId, ct);
            if (session is null) return Result<SessionViewModel>.Fail("Session Not Found");
            else
            {
                var mappedSession = _mapper.Map<Session, SessionViewModel>(session);
                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
                return Result<SessionViewModel>.OK(mappedSession);
            }

            
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAysnc(ct: ct);
            if (trainers == null) return [];
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAysnc(sessionId, ct);
            if (session == null)
                return Result<UpdateSessionViewModel>.Fail("Session Not Found");
            if (session.StartDate <= DateTime.Now) 
                return Result<UpdateSessionViewModel>.Fail("Can Not Update Session Already Started");
            var bookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookingCount > 0)
                return Result<UpdateSessionViewModel>.Fail("Can Not Update Session That Has Already Bookings");

            var mappedSession = _mapper.Map<Session, UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.OK(mappedSession);
        }

        public async Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAysnc(sessionId, ct);
            if (session == null) return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Can Not Update Session That Has Already Started");
            if (model.EndDate <= model.StartDate)
                return Result.Validation("End Date Must Be After StartDate");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookingCount > 0)
                return Result.Fail("Can Not Update Session That Has Already Has Bookings");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start Date Must Be In The Future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAysnc(session.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAysnc(session.CategoryId);
          

            var isValid = Enum.TryParse<Specialty>(category?.CategoryName, true, out var categorySpecialty);
            if (!isValid || trainer.Specialty != categorySpecialty) return Result.Validation("trainer Specialty Does Not Match Category Specialty");

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            _unitOfWork.SessionRepository.Update(session);

            var result = await _unitOfWork.SaveChanges();

            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Session");

        }

        public async Task<Result> DeleteSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAysnc(sessionId, ct);
            if (session == null) return Result.NotFound("Session Not Found");

            if (session.EndDate >= DateTime.Now)
                return Result.Fail("Can Not Delete Session That Has Not Ended Yet");

            var bookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookingCount > 0)
                return Result.Fail("Can Not Delete Session That Has Bookings");


            _unitOfWork.SessionRepository.Delete(session);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Fail To Delete Session");
        }
    }
}
