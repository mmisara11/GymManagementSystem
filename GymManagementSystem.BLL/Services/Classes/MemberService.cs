using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Attachment;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _iMapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _iMapper = mapper;
            _attachmentService = attachmentService;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAysnc(ct:ct);
            if (!members.Any()) return [];

            var memberViewModels = _iMapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            
                return memberViewModels;
            
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAysnc(MemberId, ct);
            if (member == null) return null;
            var model = _iMapper.Map<Member , MemberDetailsViewModel>(member);
            var activeMembership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(x => x.MemberId == MemberId && x.EndDate > DateTime.Now);
            if (activeMembership is not null)
            {
                var activePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAysnc(activeMembership.PlanId, ct);
                model.PlanName = activePlan?.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToString();
                model.MembershipEndDate = activeMembership.EndDate.ToString();
                
            }
            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == memberId , ct:ct);
            if (record == null) return null;
            var memberHealthRecord = _iMapper.Map<HealthRecord , HealthRecordViewModel>(record);

            return memberHealthRecord;
            

        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAysnc(memberId, ct);
            if (member is null) return null;
            else
                return _iMapper.Map<MemberToUpdateViewModel>(member);
        }
        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Check Email
            var emailExists = await _unitOfWork.GetRepository<Member>().AnyAysnc(m => m.Email == model.Email, ct);
            // Check Phone
            var phoneExists = await _unitOfWork.GetRepository<Member>().AnyAysnc(m => m.Phone == model.Phone, ct);

            // Email Or Phone Exists Return False
            if (emailExists || phoneExists) return Result.Fail("Email or phone already exists.");

            // Upload Photo
            var storedPhotoName =  await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPhoto");
            if (String.IsNullOrWhiteSpace(storedPhotoName)) return Result.Validation("Invaild Uploaded Image");

            var member = _iMapper.Map<Member>(model);
            member.Photo = storedPhotoName;
            _unitOfWork.GetRepository<Member>().Add(member); // Add Local
            var result = await _unitOfWork.SaveChanges(ct);
            if(result > 0)
                return Result.OK();
            else
            {
                _attachmentService.Delete(storedPhotoName, "MembersPhoto");
                return Result.Fail("Failed To Create Member.");
            }
        }

        public async Task<Result> UpdateMemberAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAysnc(memberId, ct);
            if (member == null) return Result.Fail("Member not found.");

            var emailExist = await _unitOfWork.GetRepository<Member>().AnyAysnc(m => m.Email == model.Email && m.Id != memberId);
            var phoneExist = await _unitOfWork.GetRepository<Member>().AnyAysnc(m => m.Phone == model.Phone && m.Id != memberId);
            if (emailExist || phoneExist) return Result.Fail("Email or phone already exists.");
            _iMapper.Map(model, member);

            member.UpdatedAt = DateTime.Now;
           _unitOfWork.GetRepository<Member>().Update(member);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Update Member.");
        }
        public async Task<Result> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAysnc(memberId, ct);
            if (member == null) return Result.Fail("Member not found.");
            var hasFutureBookings = await _unitOfWork.GetRepository<Booking>().AnyAysnc(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now , ct);
            if (hasFutureBookings) return Result.Fail("Member has future bookings.");

                 _unitOfWork.GetRepository<Member>().Delete(member);
            var result = await _unitOfWork.SaveChanges(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Remove Member.");
            
        }
    }
}
