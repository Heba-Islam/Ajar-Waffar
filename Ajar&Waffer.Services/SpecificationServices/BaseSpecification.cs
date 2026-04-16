using Ajar_Waffer.Domain.Entities;
using Ajar_Waffer.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices
{
    public abstract class BaseSpecification<T,Tkey> : ISpecification<T,Tkey> where T : BaseEntity<Tkey>
    {
        #region Filteration
        public Expression<Func<T, bool>>? Criteria { get; private set; }


        protected BaseSpecification(Expression<Func<T, bool>>? criteria = null)
        {
            Criteria = criteria;
        }
        #endregion

        #region Includes
        public ICollection<Expression<Func<T, object>>> Includes { get; } = [];

        protected void AddInclude(Expression<Func<T, object>> include)
            => Includes.Add(include);

        public ICollection<string> IncludeStrings { get; } = [];

        protected void AddInclude(string includeString)
            => IncludeStrings.Add(includeString);

        #endregion

        #region Sorting 
        public Expression<Func<T, object>>? OrderBy { get; private set; }
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        protected void AddOrderBy(Expression<Func<T, object>> orderBy)
            => OrderBy = orderBy;

        protected void AddOrderByDescending(Expression<Func<T, object>> orderByDesc)
            => OrderByDescending = orderByDesc; 
        #endregion

        #region Pagination
        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool IsPagingEnabled { get; private set; }

        protected void ApplyPaging(int pageIndex, int pageSize)
        {
            Skip = (pageIndex - 1) * pageSize;
            Take = pageSize;
            IsPagingEnabled = true;
        } 
        #endregion

    }
}
