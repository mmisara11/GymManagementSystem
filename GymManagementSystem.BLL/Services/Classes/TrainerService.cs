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
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        public TrainerService(IGenericRepository<Trainer> trainerRepository, IGenericRepository<Session> sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trianers = await _trainerRepository.GetAllAysnc(ct:ct);
            if (!trianers.Any()) return [];
            return trianers.Select(t => new TrainerViewModel()
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialties = t.Specialty.ToString()
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAysnc(trainerId, ct);
            if (trainer == null) return null;
            return new TrainerViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Address = $"{trainer.Address.BuilingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Specialties = trainer.Specialty.ToString()
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAysnc(t => t.Phone == model.Phone))
                return false;
            if (await _trainerRepository.AnyAysnc(t => t.Email == model.Email))
                return false;
            var trainer = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialties,
                UpdatedAt = DateTime.Now,
                Address = new Address()
                {
                    BuilingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }

            };

            var result = await _trainerRepository.AddAysnc(trainer, ct);
            return result > 0;
                
            
        }
        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAysnc(trainerId, ct);
            if (trainer == null)
                return null;
            else
                return new TrainerToUpdateViewModel()
                {
                    Name = trainer.Name,
                    Email = trainer.Email,
                    Phone = trainer.Phone,
                    BuildingNumber = trainer.Address.BuilingNumber,
                    Street = trainer.Address.Street,
                    City = trainer.Address.City,
                    Specialties = trainer.Specialty

                };
            
            
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAysnc(trainerId, ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAysnc(t => t.Email == model.Email && t.Id != trainerId, ct))
                return false;
            if (await _trainerRepository.AnyAysnc(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.BuilingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.Specialty = model.Specialties;
            trainer.UpdatedAt = DateTime.Now;

            var result = await _trainerRepository.UpdateAysnc(trainer, ct);
            return result > 0;
        }
        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAysnc(trainerId, ct);
            if (trainer is null) return false;

            var hasFutureSessions = await _sessionRepository.AnyAysnc(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now);
            if (hasFutureSessions)
                return false;

            var result = await _trainerRepository.DeleteAysnc(trainer, ct);
            return result > 0;

        }
    }
}
