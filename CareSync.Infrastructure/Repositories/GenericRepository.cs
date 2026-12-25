using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Contracts;
using CareSync.Infrastructure.Data.DbContext;
using CareSync.Infrastructure.Evaluator;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Repositories
{
    public class GenericRepository<T, TKey> : IGenericRepository<T, TKey>where T : BaseEntity<TKey>
    {
        private readonly CareSyncDbContext dbContext;

        public GenericRepository(CareSyncDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()=> await dbContext.Set<T>().AsNoTracking().ToListAsync();

        public async Task<T?> GetByIdAsync(TKey id) => await dbContext.Set<T>().FindAsync(id);

        public async Task AddAsync(T entity) => await dbContext.Set<T>().AddAsync(entity);

        public void Update(T entity)=> dbContext.Set<T>().Update(entity);

        public void Delete(T entity) => dbContext.Set<T>().Remove(entity);

        public async Task<IReadOnlyList<T>> GetAllWithSpecificationAsync( ISpecification<T, TKey> specification)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<T>(), specification);
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetWithSpecificationAsync(ISpecification<T, TKey> specification)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<T>(), specification);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecification<T, TKey> specification)
        {
            var query = dbContext.Set<T>().AsQueryable();
            if (specification.Criteria != null) query = query.Where(specification.Criteria);
            return await query.CountAsync();
        }

        public async Task<bool> AnyAsync( ISpecification<T, TKey> specification)
        {
            var query = dbContext.Set<T>().AsQueryable();
            if (specification.Criteria != null) query = query.Where(specification.Criteria);
            return await query.AnyAsync();
        }
    }
}
