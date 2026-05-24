using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class MockPlanRepository : IPlanRepository
    {
        public Task<int> AddAysnc(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAysnc(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Plan>> GetAllAysnc(bool tracking = false, CancellationToken ct = default)
        {
             List<Plan> testPlans = new List<Plan>()
            {
                new Plan(){Name = "Test Plan 001"}
            };

            return  testPlans;
        }

        public Task<Plan?> GetByIdAysnc(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAysnc(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
