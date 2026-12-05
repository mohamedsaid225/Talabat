using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Repositories.Contract;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _dbContext;

        //private Dictionary<string, GenericRepository<BaseEntity>> _repositories;

        private Hashtable _repositories;

        public UnitOfWork(StoreContext dbContext) // Ask CLR for Creating Object from DbContext Implicitly 
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var key = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(key))
            {
                var repository = new GenericRepository<TEntity>(_dbContext);

                _repositories.Add(key, repository);
            }

            return _repositories[key] as IGenericRepository<TEntity>;
        }

        //public async Task<int> CompleteAsync()
        //    => await _dbContext.SaveChangesAsync();

        public async Task<int> CompleteAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("========== DATABASE ERROR ==========");

                Console.WriteLine(ex.Message);

                Console.WriteLine("========== INNER EXCEPTION ==========");

                Console.WriteLine(ex.InnerException?.Message);

                Console.WriteLine("========== BASE EXCEPTION ==========");

                Console.WriteLine(ex.GetBaseException().Message);

                throw;
            }
        }

        public async ValueTask DisposeAsync()
            => await _dbContext.DisposeAsync();

        
    }
}
