using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Membership> _membershipRepository;
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        private readonly IGenericRepository<Booking> _bookingRepository;

        public MemberService(IGenericRepository<Member> memberRepository ,
            IGenericRepository<Membership> membershipRepository,
            IGenericRepository<Plan> planRepository,
            IGenericRepository<HealthRecord> healthRecordRepository,
            IGenericRepository<Booking> bookingRepository)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _healthRecordRepository = healthRecordRepository;
            _bookingRepository = bookingRepository;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAysnc(ct:ct);
            if (!members.Any()) return [];

            var memberViewModels = members.Select(m => new MemberViewModel
            {
                Email = m.Email,
                Name = m.Name,
                Gender = m.Gender.ToString(),
                Id = m.Id,
                Phone = m.Phone,

            });
            
                return memberViewModels;
            
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAysnc(MemberId, ct);
            if (member == null) return null;
            var model = new MemberDetailsViewModel()
            {
                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Phone = member.Phone,
                Address = $"{member.Address.BuilingNumber} , {member.Address.Street} , {member.Address.City}",
            };
            var activeMembership = await _membershipRepository.FirstOrDefaultAsync(x => x.MemberId == MemberId && x.EndDate > DateTime.Now);
            if (activeMembership is not null)
            {
                var activePlan = await _planRepository.GetByIdAysnc(activeMembership.PlanId, ct);
                model.PlanName = activePlan?.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToString();
                model.MembershipEndDate = activeMembership.EndDate.ToString();
                
            }
            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _healthRecordRepository.FirstOrDefaultAsync(x => x.MemberId == memberId , ct:ct);
            if (record == null) return null;
            var memberHealthRecord = new HealthRecordViewModel()
            {
                Height = record.Height,
                Weight = record.Weight,
                BloodType = record.BloodType,
                Note = record.Note
            };

            return memberHealthRecord;
            

        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAysnc(memberId, ct);
            if (member is null) return null;
            else
                return new MemberToUpdateViewModel()
                {
                    Phone = member.Phone,
                    Email = member.Email,
                    City = member.Address.City,
                    BuildingNumber = member.Address.BuilingNumber,
                    Name = member.Name,
                    Photo = member.Photo,
                    Street = member.Address.Street

                };
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Check Email
            var emailExists = await _memberRepository.AnyAysnc(m => m.Email == model.Email, ct);
            // Check Phone
            var phoneExists = await _memberRepository.AnyAysnc(m => m.Phone == model.Phone, ct);

            // Email Or Phone Exists Return False
            if (emailExists || phoneExists) return false;
            // Else Create Member And Return True
            var member = new Member() 
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Address = new Address()
                {
                    BuilingNumber = model.BuidingNumber,
                    City = model.City,
                    Street = model.Street,
                },
                HealthRecord = new HealthRecord()
                {
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight,
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Note = model.HealthRecordViewModel.Note,
                },

            };
            
           var result = await _memberRepository.AddAysnc(member);
            return result >0;
        }

        public async Task<bool> UpdateMemberAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAysnc(memberId, ct);
            if (member == null) return false;

            var emailExist = await _memberRepository.AnyAysnc(m => m.Email == model.Email && m.Id != memberId);
            var phoneExist = await _memberRepository.AnyAysnc(m => m.Phone == model.Phone && m.Id != memberId);
            if (emailExist || phoneExist) return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.Address.BuilingNumber = model.BuildingNumber;
            member.UpdatedAt = DateTime.Now;

           var result =  await _memberRepository.UpdateAysnc(member , ct);
            return result > 0;
        }
        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAysnc(memberId, ct);
            if (member == null) return false;
            var hasFutureBookings = await _bookingRepository.AnyAysnc(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now , ct);
            if (hasFutureBookings) return false;

               var result = await _memberRepository.DeleteAysnc(member, ct);
            return result > 0;
            
        }
    }
}
