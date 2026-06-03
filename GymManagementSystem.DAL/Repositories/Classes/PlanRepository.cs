using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class PlanRepository : IGenericRepository<Plan>
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAysnc(bool tracking = false, CancellationToken ct = default)
        {
            //if (tracking)
            //{
            //    return await dbContext.Plans.ToListAsync(ct);
            //}
            //else
            //{
            //    return await dbContext.Plans.AsNoTracking().ToListAsync(ct);
            //}
            IQueryable<Plan> query = tracking ?  dbContext.Plans : dbContext.Plans.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAysnc(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync(id, ct);
        }
        public async Task<int> AddAysnc(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Add(plan);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAysnc(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Remove(plan);
            return await dbContext.SaveChangesAsync(ct);
        }


        public async Task<int> UpdateAysnc(Plan plan, CancellationToken ct = default)
        {
            dbContext.Plans.Update(plan);
            return await dbContext.SaveChangesAsync(ct);
        }

        public Task<bool> AnyAysnc(Expression<Func<Plan, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
