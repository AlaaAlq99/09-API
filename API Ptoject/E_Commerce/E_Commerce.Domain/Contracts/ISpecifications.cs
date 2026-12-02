
using E_Commerce.Domain.Entities.Common;
using System.Linq.Expressions;

namespace E_Commerce.Domain.Contracts
{
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {

        ICollection<Expression<Func<TEntity, object>>> IncludeExpressions {  get; }

        Expression<Func<TEntity, bool>> cretria { get;}
        Expression<Func<TEntity, object>> orderby { get;}
        Expression<Func<TEntity, object>> orderbyDesending { get;}

        public int take { get; }
        public int skip { get; }

        public bool isPagination    { get; }

}
}
