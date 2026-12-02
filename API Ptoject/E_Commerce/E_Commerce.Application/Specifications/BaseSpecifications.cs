
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {

        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get;  } = [];

        public Expression<Func<TEntity, bool>> cretria { get; private set; }

        public Expression<Func<TEntity, object>> orderby { get; private set; }

        public Expression<Func<TEntity, object>> orderbyDesending { get; private set; }

        public int take { get; private set; }

        public int skip { get; private set; }

        public bool isPagination { get; private set; }

        protected void AddPagination(int pageSize, int pageIndex)
        {
            isPagination = true;
            take = pageSize;
            skip = (pageIndex - 1) * pageSize;
        }
        protected void AddorderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            orderby = orderByExpression;
        }
        protected void AddorderByDescending(Expression<Func<TEntity, object>> orderByDescendingExpression)
        {
            orderbyDesending = orderByDescendingExpression;
        }

        protected void AddInclude(Expression<Func<TEntity, object>> include) 
        {
            IncludeExpressions.Add(include);
        }
        protected void AddCondition (Expression<Func<TEntity, bool>> condition) 
        {
            cretria=condition;
        }
       
    }
}
