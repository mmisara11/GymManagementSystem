using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity , new() 
    {
        Task<IEnumerable<TEntity>> GetAllAysnc(bool tracking = false, CancellationToken ct = default);
        Task<TEntity?> GetByIdAysnc(int id, CancellationToken ct = default);
        Task<int> AddAysnc(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAysnc(TEntity entity, CancellationToken ct = default);
        Task<int> DeleteAysnc(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAysnc(Expression<Func<TEntity , bool>> predicate , CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default , bool tracking = false);
    }
}
