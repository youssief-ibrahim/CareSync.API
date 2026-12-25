using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Contracts;
using CareSync.Infrastructure.Data.DbContext;

namespace CareSync.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CareSyncDbContext dbContext;
        private readonly Dictionary<Type, object> _repositories = [];

        public UnitOfWork(CareSyncDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public IGenericRepository<T, TKey> GetRepository<T, TKey>() where T : BaseEntity<TKey>
        {
            var type = typeof(T);
            if (_repositories.TryGetValue(type, out object? repository))
            {
                return (IGenericRepository<T, TKey>)repository!;
            }
            var newRepository = new GenericRepository<T, TKey>(dbContext);
            _repositories[type] = newRepository;
            return newRepository;
        }

        public async Task<int> SaveChangesAsync() => await dbContext.SaveChangesAsync();
    }
}
