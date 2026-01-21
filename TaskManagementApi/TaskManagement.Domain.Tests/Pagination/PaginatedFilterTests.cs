using FluentAssertions;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Pagination
{
    public class PaginatedFilterTests
    {
        [Theory]
        [InlineData(0, 10)]
        [InlineData(-1, 10)]
        [InlineData(int.MinValue, 10)]
        public void Ctor_ShouldThrow_WhenPageIsLessThanOne(int invalidPage, int pageSize)
        {
            // Act
            Action act = () => new PaginatedFilter(invalidPage, pageSize);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Page cannot be less than 1.");
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        [InlineData(1, int.MinValue)]
        public void Ctor_ShouldThrow_WhenPageSizeIsLessThanOne(int page, int invalidPageSize)
        {
            // Act
            Action act = () => new PaginatedFilter(page, invalidPageSize);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Page size cannot be less than 1.");
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(1, 10)]
        [InlineData(2, 25)]
        [InlineData(5, 100)]
        public void Ctor_ShouldSetProperties_ForValidInputs(int page, int pageSize)
        {
            // Act
            var filter = new PaginatedFilter(page, pageSize);

            // Assert
            filter.Page.Should().Be(page);
            filter.PageSize.Should().Be(pageSize);
        }

        [Theory]
        [InlineData(int.MaxValue, 1)]
        [InlineData(1, int.MaxValue)]
        [InlineData(int.MaxValue, int.MaxValue)]
        public void Ctor_ShouldSupport_LargeValues(int page, int pageSize)
        {
            // Act
            var filter = new PaginatedFilter(page, pageSize);

            // Assert
            filter.Page.Should().Be(page);
            filter.PageSize.Should().Be(pageSize);
        }
    }
}
