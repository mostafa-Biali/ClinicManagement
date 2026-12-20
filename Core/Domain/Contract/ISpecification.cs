using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Domain.Contract
{
    public interface ISpecification<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        //Signature for Property Expression ==> Where 
        public Expression<Func<TEntity , bool>>? Criteria { get; }
        //Signature for Property Expression ==> Include
        //Include(d => d.Department)
        public List<Expression<Func<TEntity , object>>> IncludeExpression { get; }
        public IReadOnlyList<Func<IQueryable<TEntity> , IQueryable<TEntity>>> Includes { get; }
    }
}
