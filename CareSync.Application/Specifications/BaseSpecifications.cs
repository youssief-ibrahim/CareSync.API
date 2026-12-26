using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Contracts;

namespace CareSync.Application.Specifications
{
    public abstract class BaseSpecifications<T, TKey> : ISpecification<T, TKey> where T : BaseEntity<TKey>
    {
        #region Criteria
        public Expression<Func<T, bool>>? Criteria { get; }
        //protected BaseSpecifications() { } 
        protected BaseSpecifications(Expression<Func<T, bool>>? criteria=null)
        {
            Criteria = criteria;
        }
        #endregion

        #region Include
        public ICollection<Expression<Func<T, object>>> IncludeExpressions { get; } = [];
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        #endregion

        #region Sorting
        public Expression<Func<T, object>>? OrderBy { get; private set; }

        public Expression<Func<T, object>>? OrderByDescending { get; private set; }
        protected void AddOrderAsc(Expression<Func<T, object>> Orderasc)
        {
            OrderBy = Orderasc;
            OrderByDescending = null;
        }
        protected void AddOrderDec(Expression<Func<T, object>> OrderDecc)
        {
            OrderByDescending = OrderDecc;
            OrderBy = null;
        }
        #endregion
    }
}
