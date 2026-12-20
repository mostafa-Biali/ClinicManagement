using Domain.Contract;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Service.Specification
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public BaseSpecification(Expression<Func<TEntity ,bool>>? criteria)
        {
            Criteria = criteria;
        }
        public Expression<Func<TEntity, bool>>? Criteria { get;private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpression { get;} = new();

        private readonly List<Func<IQueryable<TEntity>, IQueryable<TEntity>>> _Includes = new();
        public IReadOnlyList<Func<IQueryable<TEntity>, IQueryable<TEntity>>> Includes => _Includes;

        public void AddIncludes(Expression<Func<TEntity, object>> expression)
        {
            IncludeExpression.Add(expression);
            
        }
       protected void AddInclude(Func<IQueryable<TEntity>, IQueryable<TEntity>> Include)
        {
            _Includes.Add(Include);
        }
    }
}
