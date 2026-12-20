using Domain.Contract;
using Domain.Entities;
using Persistence.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClinicDbContext _dbContext;
        private readonly ConcurrentDictionary<string, object> _repository;
        public UnitOfWork(ClinicDbContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new();
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
         => (IGenericRepository<TEntity, TKey>)_repository.GetOrAdd(typeof(TEntity).Name, (_) => new GenericRepository<TEntity, TKey>(_dbContext));


        public async Task<int> SaveChangesAsync()
        => await _dbContext.SaveChangesAsync();

  
    }
}
