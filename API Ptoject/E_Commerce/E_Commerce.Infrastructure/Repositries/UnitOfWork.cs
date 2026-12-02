using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;

namespace E_Commerce.Infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> repos = [];
        private readonly ECommerceDbContext _dbContext;

        public UnitOfWork(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
            var typeName = typeof(TEntity).Name;
            //check repos 
            if (repos.TryGetValue(typeName, out var repo)) return (IGenericRepository<TEntity, TKey>)repo;
            else 
            {
                var newRepo = new GenericRepository<TEntity, TKey>(_dbContext);
                repos[typeName] = newRepo;
                return newRepo;
            }
            
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
