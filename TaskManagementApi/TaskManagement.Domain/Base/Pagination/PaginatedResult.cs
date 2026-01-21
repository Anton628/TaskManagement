using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Base.Pagination
{
    /// <summary>
    /// Represents a paginated query result containing the items for the current page,
    /// totalCount and page settings
    /// </summary>
    /// <typeparam name="T">result type</typeparam>
    public class PaginatedResult<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int TotalCount { get; }
        public int Page { get; }
        public int PageSize { get; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;

        public PaginatedResult(IEnumerable<T> items, int totalCount, int page, int pageSize)
        {
            Items = items?.ToList().AsReadOnly() ?? throw new DomainException("Cannot initialize empty items");

            if (totalCount < 0)
                throw new DomainException("Count cannot be less than 0.");

            TotalCount = totalCount;

            if (page < 1)
                throw new DomainException("Page cannot be less than 1.");

            Page = page;

            if (pageSize < 1)
                throw new DomainException("Page size cannot be less than 1.");

            PageSize = pageSize;
        }
    }

}
