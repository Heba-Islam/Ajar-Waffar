using Ajar_Waffer.Domain.Entities;
using Ajar_Waffer.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence
{
    public class SpecificationEvaluator
    {
        public static IQueryable<TEntity> GetQuery<TEntity,TKey>(IQueryable<TEntity> inputQuery, ISpecification<TEntity,TKey> spec) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            if (spec is not null)
            {
                if (spec.Criteria is not null)
                    query = query.Where(spec.Criteria);

                if (spec.Includes != null && spec.Includes.Any())
                {
                    query = spec.Includes.Aggregate(query,
                        (current, include) => current.Include(include));
                }

                if (spec.IncludeStrings != null && spec.IncludeStrings.Any())
                {
                    query = spec.IncludeStrings.Aggregate(query,
                        (current, include) => current.Include(include));
                }


                if (spec.OrderBy is not null)
                    query = query.OrderBy(spec.OrderBy);

                if (spec.OrderByDescending is not null)
                    query = query.OrderByDescending(spec.OrderByDescending);

                if (spec.IsPagingEnabled)
                    query = query.Skip(spec.Skip).Take(spec.Take);
            }
            return query;
        }
    }
}
