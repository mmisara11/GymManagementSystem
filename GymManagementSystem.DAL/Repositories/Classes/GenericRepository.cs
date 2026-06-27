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
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        private readonly DbSet<TEntity> _set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _set = _dbContext.Set<TEntity>();
        }

        public void Add(TEntity entity)
        {
            _set.Add(entity);
          
        }

        public void Update(TEntity entity)
        {
            _set.Update(entity);
            
        }

        public void Delete(TEntity entity)
        {
            _set.Remove(entity);
            
        }

        public Task<bool> AnyAysnc(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
           return _set.AsNoTracking().AnyAsync(predicate, ct);
        }
        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? condition = null, CancellationToken ct = default)
        {
          
            return condition == null ? await _set.AsNoTracking().CountAsync(ct) : await _set.AsNoTracking().CountAsync(condition, ct);


        }


        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default, bool tracking = false)
        {
            IQueryable<TEntity> query = tracking ? _set : _set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<TEntity>> GetAllAysnc(Expression<Func<TEntity, bool>>? predicate = null, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _set : _set.AsNoTracking();
            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAysnc(int id, CancellationToken ct = default)=> await _set.FindAsync(id , ct);


    }
}
