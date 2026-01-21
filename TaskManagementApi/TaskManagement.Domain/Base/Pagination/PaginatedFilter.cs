using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Base.Pagination
{

    // <summary>
    /// Defines pagination parameters for a query, including
    /// the current page number and the size of each page.
    /// </summary>
    public class PaginatedFilter
    {
        public int Page { get; }

        public int PageSize { get; }

        public PaginatedFilter(int page, int pageSize)
        {
            if (page < 1)
                throw new DomainException("Page cannot be less than 1.");

            Page = page;

            if (pageSize < 1)
                throw new DomainException("Page size cannot be less than 1.");

            PageSize = pageSize;
        }
    }
}
