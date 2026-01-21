using FluentAssertions;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Pagination
{
    public class PaginatedResultTests
    {
        [Fact]
        public void Ctor_ShouldThrow_WhenItemsIsNull()
        {
            // Arrange
            IEnumerable<int>? items = null;

            // Act
            Action act = () => new PaginatedResult<int>(items!, totalCount: 0, page: 1, pageSize: 10);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Cannot initialize empty items");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Ctor_ShouldThrow_WhenTotalCountIsNegative(int invalidTotalCount)
        {
            // Arrange
            var items = new[] { 1, 2, 3 };

            // Act
            Action act = () => new PaginatedResult<int>(items, invalidTotalCount, page: 1, pageSize: 10);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Count cannot be less than 0.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Ctor_ShouldThrow_WhenPageIsLessThanOne(int invalidPage)
        {
            // Arrange
            var items = new[] { 1, 2 };

            // Act
            Action act = () => new PaginatedResult<int>(items, totalCount: 2, page: invalidPage, pageSize: 10);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Page cannot be less than 1.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Ctor_ShouldThrow_WhenPageSizeIsLessThanOne(int invalidPageSize)
        {
            // Arrange
            var items = new[] { 1, 2 };

            // Act
            Action act = () => new PaginatedResult<int>(items, totalCount: 2, page: 1, pageSize: invalidPageSize);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Page size cannot be less than 1.");
        }

        [Theory]
        [InlineData(0, 1, 1, 0)]   // no items, pageSize 1 -> totalPages 0
        [InlineData(1, 1, 1, 1)]   // 1 count, size 1 -> 1
        [InlineData(10, 5, 1, 2)]  // exact multiple -> 2
        [InlineData(11, 5, 1, 3)]  // remainder -> ceil
        [InlineData(99, 10, 1, 10)] // 9.9 -> 10
        public void TotalPages_ShouldComputeCorrectly(int totalCount, int pageSize, int page, int expectedTotalPages)
        {
            // Arrange
            var items = Enumerable.Range(1, Math.Min(totalCount, pageSize));

            // Act
            var result = new PaginatedResult<int>(items, totalCount, page, pageSize);

            // Assert
            result.TotalPages.Should().Be(expectedTotalPages);
        }

        [Theory]
        [InlineData(1, 10, 0, false, false)] // totalCount=0 -> totalPages=0; HasPrevious=false; HasNext=false
        [InlineData(1, 10, 100, false, true)] // on first page, has next
        [InlineData(2, 10, 100, true, true)] // middle page -> prev & next
        [InlineData(10, 10, 100, true, false)] // last page -> prev only
        [InlineData(1, 5, 5, false, false)] // exactly one page -> no prev/next
        public void HasPrevious_HasNext_ShouldReflectPosition(
            int page, int pageSize, int totalCount, bool expectedPrev, bool expectedNext)
        {
            // Arrange
            var items = Enumerable.Range(1, Math.Min(totalCount, pageSize));

            // Act
            var result = new PaginatedResult<int>(items, totalCount, page, pageSize);

            // Assert
            result.HasPrevious.Should().Be(expectedPrev);
            result.HasNext.Should().Be(expectedNext);
        }

        [Fact]
        public void TotalPages_ShouldBeZero_When_TotalCountIsZero()
        {
            // Arrange
            var items = Array.Empty<int>();

            // Act
            var result = new PaginatedResult<int>(items, totalCount: 0, page: 1, pageSize: 10);

            // Assert
            result.TotalPages.Should().Be(0);
            result.HasPrevious.Should().BeFalse();
            result.HasNext.Should().BeFalse();
        }
    }
}
