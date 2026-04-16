using Ajar_Waffer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Interfaces
{
    public interface ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        ICollection<Expression<Func<TEntity, object>>> Includes { get; }
        ICollection<string> IncludeStrings { get; }


        Expression<Func<TEntity, bool>>? Criteria { get; }

        Expression<Func<TEntity, object>>? OrderBy { get; }

        Expression<Func<TEntity, Object>>? OrderByDescending { get; }

        int Skip { get; }
        int Take { get; }

        bool IsPagingEnabled { get; }

    }
}
