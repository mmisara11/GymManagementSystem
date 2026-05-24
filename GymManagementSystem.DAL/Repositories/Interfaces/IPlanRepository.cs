using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAysnc(bool tracking = false , CancellationToken ct = default);
        Task<Plan?> GetByIdAysnc(int id, CancellationToken ct = default);
        Task<int> AddAysnc(Plan plan, CancellationToken ct = default);
        Task<int> UpdateAysnc(Plan plan, CancellationToken ct = default);
        Task<int> DeleteAysnc(Plan plan, CancellationToken ct = default);
    }
}
