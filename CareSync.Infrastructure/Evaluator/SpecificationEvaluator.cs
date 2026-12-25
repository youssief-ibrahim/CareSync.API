using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Evaluator
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<T> CreateQuery<T, TKey>(IQueryable<T> EntiryPoint, ISpecification<T, TKey> specification) where T : BaseEntity<TKey>
        {
            var query = EntiryPoint;

            if (specification != null)
            {
                if (specification.Criteria != null)
                {
                    query = query.Where(specification.Criteria);
                }

                if (specification.IncludeExpressions != null && specification.IncludeExpressions.Any())
                {
                    foreach (var expression in specification.IncludeExpressions)
                    {
                        query = query.Include(expression);
                    }
                }

                if (specification.OrderBy != null)
                {
                    query = query.OrderBy(specification.OrderBy);
                }

                else if (specification.OrderByDescending != null)
                {
                    query = query.OrderByDescending(specification.OrderByDescending);
                }
            }
            return query;
        }
    }
}
