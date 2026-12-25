using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;

namespace CareSync.Domain.Contracts
{
    public interface IGenericRepository<T, TKey> where T : BaseEntity<TKey>
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        //Task<IReadOnlyList<T>> GetAllWithSpecificationAsync(ISpecification<T, TKey> specification);

        Task<T?> GetByIdAsync(TKey id);

        //Task<T?> GetWithSpecificationAsync(ISpecification<T, TKey> specification);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        //Task<int> CountAsync(ISpecification<T, TKey> specification);

        //Task<bool> AnyAsync(ISpecification<T, TKey> specification);
    }
}
