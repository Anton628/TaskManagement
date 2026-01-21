using System.Linq.Expressions;
using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Infrastructure.Extensions
{
    public static class QueryableExtensions
    {

        /// <summary>
        /// Applies one or more dynamic orderings to the query using strongly typed
        /// key selector expressions mapped from domain ordering enums.
        /// Ensures SQL-translatable ordering without reflection or string-based access.
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <typeparam name="TOrderEnum">Enum for selecting different fields</typeparam>
        /// <param name="source">query</param>
        /// <param name="orderings">received list of orderings</param>
        /// <param name="keySelectors">functions to order mapped to enum</param>
        /// <returns>ordered query or same query if ordering list is empty</returns>
        /// <exception cref="DomainException"></exception>
        public static IQueryable<T> ApplyOrderings<T, TOrderEnum>(
            this IQueryable<T> source,
            IReadOnlyList<Ordering<TOrderEnum>> orderings,
            IReadOnlyDictionary<TOrderEnum, LambdaExpression> keySelectors) where TOrderEnum : Enum
        {
            if (source is null)
                throw new DomainException("Source cannot be null.");

            if (orderings is null)
                throw new DomainException("Orderings cannot be null.");

            IOrderedQueryable<T>? ordered = null;

            for (var i = 0; i < orderings.Count; i++)
            {
                var ordering = orderings[i];
                var enumName = Enum.GetName(ordering.Field.GetType(), ordering.Field);
                if (!keySelectors.TryGetValue(ordering.Field, out var selector))
                    throw new DomainException($"No key selector registered for {enumName}.");

                if (selector is not LambdaExpression le || le.Parameters.Count != 1 || le.Parameters[0].Type != typeof(T))
                    throw new DomainException($"Key selector for {enumName} must be a lambda of type Expression<Func<{typeof(T).Name}, TKey>>.");

                if (i == 0)
                {
                    ordered = ApplyFirst(source, ordering.Direction, selector);
                }
                else
                {
                    ordered = ApplyNext(ordered!, ordering.Direction, selector);
                }
            }

            return ordered ?? source;
        }


        /// <summary>
        /// Applies pagination to the query using the provided PaginatedFilter,
        /// translating the page and page size into Skip/Take for efficient paging.
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <param name="source">query</param>
        /// <param name="filter">pagination parameters</param>
        /// <returns>paginated query</returns>
        /// <exception cref="DomainException"></exception>
        public static IQueryable<T> Paginate<T>(
            this IQueryable<T> source,
            PaginatedFilter filter)
        {
            if (source is null)
                throw new DomainException("Source cannot be null.");

            if (filter is null)
                throw new DomainException("Filter cannot be null.");

            var pageIndex = filter.Page - 1;

            return source
                .Skip(pageIndex * filter.PageSize)
                .Take(filter.PageSize);
        }

        private static IOrderedQueryable<T> ApplyFirst<T>(
            IQueryable<T> source,
            OrderDirection direction,
            LambdaExpression selector)
        {
            return direction == OrderDirection.Asc
                ? Queryable.OrderBy(source, (dynamic)selector)
                : Queryable.OrderByDescending(source, (dynamic)selector);
        }

        private static IOrderedQueryable<T> ApplyNext<T>(
            IOrderedQueryable<T> source,
            OrderDirection direction,
            LambdaExpression selector)
        {
            return direction == OrderDirection.Asc
                ? Queryable.ThenBy(source, (dynamic)selector)
                : Queryable.ThenByDescending(source, (dynamic)selector);
        }
    }
}
