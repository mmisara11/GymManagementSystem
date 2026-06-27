using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbContext;
        public ISessionRepository SessionRepository { get; }
        public IBookingRepository BookingRepository { get; }
        public IMembershipRepository MembershipRepository { get; }

        private readonly Dictionary<string, object> _repositories = [];

        public UnitOfWork(
        GymDbContext dbContext,
        ISessionRepository sessionRepository,
        IMembershipRepository membershipRepository,
        IBookingRepository bookingRepository)
        {
            _dbContext = dbContext;
            SessionRepository = sessionRepository;
            MembershipRepository = membershipRepository;
            BookingRepository = bookingRepository;
        }


        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            // Check TEntity == ?? // Plan , Member , Trainer
            var typeName = typeof(TEntity).Name;
            // If Exists => Return
            if (_repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity>)value;
            else
            {
                // If Not => Create  - Store - Return
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[typeName] = repo;
                return repo;
            }

        }
        public async Task<int> SaveChanges(CancellationToken ct = default)
        => await _dbContext.SaveChangesAsync(ct);
    }
}
