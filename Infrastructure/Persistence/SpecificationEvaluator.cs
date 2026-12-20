using Domain.Contract;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>
            (IQueryable<TEntity> innerQuery, ISpecification<TEntity , TKey> specification) where TEntity : BaseEntity<TKey>
        {
            var query = innerQuery;
            if (specification.Criteria is not null)
                query = query.Where(specification.Criteria);
            if (specification.IncludeExpression is not null && specification.IncludeExpression.Count > 0)
                query = specification.IncludeExpression.Aggregate(query, (CurrentQuery, expression) => CurrentQuery.Include(expression));
            if (specification.Includes is not null && specification.Includes.Count > 0)
            {
                foreach (var include in specification.Includes)
                {
                    query = include(query);
                }
            }

                return query;
        }
    }
}
