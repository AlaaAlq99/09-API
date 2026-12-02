
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
     
namespace E_Commerce.Infrastructure.Specifications
{
    public class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputqurey, ISpecifications<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>, new()
        {
            var query = inputqurey;
            if (spec != null)
            {
                if (spec.cretria != null) query = query.Where(spec.cretria);
                if (spec.IncludeExpressions.Any())
                {
                    query = spec.IncludeExpressions.Aggregate(query, (current, nextexp) => current.Include(nextexp));

                }
                if ( spec.orderby != null) query = query.OrderBy(spec.orderby);
                if ( spec.orderbyDesending != null) query = query.OrderByDescending(spec.orderbyDesending);
                if (spec.isPagination) query = query.Skip(spec.skip).Take(spec.take);

            }
            return query;
        }
    }
}
