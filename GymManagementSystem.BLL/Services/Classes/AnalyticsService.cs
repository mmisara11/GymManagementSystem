using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.AnalyticsViewModels;
using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<AnalyticsViewModel> GetDashboardDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var upcomingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate > now);
            var ongingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.StartDate <= now && s.EndDate >= now);
            var completedSessions = await _unitOfWork.GetRepository<Session>().CountAsync(s => s.EndDate < now);

            var totalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(ct:ct);
            var totalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(ct:ct);

            return new AnalyticsViewModel()
            {
                ActiveMemebers =totalMembers,
                CompletedSessions = completedSessions,
                TotalTrainers = totalTrainers,
                OngoingSessions = ongingSessions,
                TotalMemebers = totalMembers, 
                UpcomingSessions = upcomingSessions
            };

        }
    }
}
