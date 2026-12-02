using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Infrastructure.Specifications;
using System.Formats.Tar;

namespace E_Commerce.Infrastructure.Repositries
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {
        private readonly ECommerceDbContext _dbCntext;
        public GenericRepository(ECommerceDbContext dbContext)
        {
            _dbCntext = dbContext;
        }

        public void Add(TEntity enity)
        {
            _dbCntext.Set<TEntity>().Add(enity);
        }

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbCntext.Set<TEntity>(), spec);
            return await query.CountAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync()
        {
            return await _dbCntext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery<TEntity, TKey>(_dbCntext.Set<TEntity>(), spec);
            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey Id)
        {
            return await _dbCntext.Set<TEntity>().FindAsync(Id);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbCntext.Set<TEntity>(), spec);
            return await query.FirstOrDefaultAsync();
        }

        public void Remove(TEntity entity)
        {
            _dbCntext.Set<TEntity>().Remove(entity);
        }

        public void update(TEntity entity)
        {
            _dbCntext.Set<TEntity>().Update(entity);
        }
    }
}
