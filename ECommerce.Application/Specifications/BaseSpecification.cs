using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Contracts;

namespace ECommerce.Application.Specifications
{
    public class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public BaseSpecification(Expression<Func<TEntity, bool>>? criteria = null)
        {
            Criteria = criteria;
        }
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];
        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }
        public Expression<Func<TEntity, bool>>? Criteria { get;  }
        public Expression<Func<TEntity, object>> OrderBy { get; private set; } = null!;
        public Expression<Func<TEntity, object>> OrderByDescinding { get; private set; } = null!;

        

        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescExpression)
        {
            OrderByDescinding = orderByDescExpression;
        }

        public int Take {get; private set;}

        public int Skip {get; private set;}

        public bool IsPaginated {get; private set;}

        protected void ApplyPagination(int pageSize, int pageIndex)
        {
            Take = pageSize;
            Skip = pageSize * (pageIndex - 1);
            IsPaginated = true;
        }

    }
    
}