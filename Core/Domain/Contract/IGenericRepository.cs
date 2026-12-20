using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contract
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntity<TKey> 
    {
        //GetAllAsync
        Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> specification);

        //GetByIdAsync
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification);
        //AddAsync 
        Task AddAsync(TEntity entity);
        //Update
        void Update(TEntity entity);
        //Delete
        void Remove(TEntity entity);

    }
}
