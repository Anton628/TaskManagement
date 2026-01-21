using FluentAssertions;
using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tests.Tasks.Models
{
    public class TaskFilterTests
    {
        private static Ordering<TaskOrdering> Ord(TaskOrdering field, OrderDirection dir)
            => new()
            { 
                Field = field, 
                Direction = dir 
            };

        [Fact]
        public void Ctor_ShouldNormalize_SearchTerm_ToLower()
        {
            // Arrange
            var mixed = "MiXeD CaSe";

            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, searchTerm: mixed);

            // Assert
            filter.SearchTerm.Should().Be("mixed case");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Ctor_ShouldKeep_SearchTerm_Null_WhenNullOrEmpty(string? term)
        {
            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, searchTerm: term);

            // Assert
            filter.SearchTerm.Should().BeNullOrEmpty();
        }

        [Fact]
        public void Ctor_ShouldSet_Statuses_ToEmpty_WhenNull()
        {
            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, searchTerm: null, statuses: null);

            // Assert
            filter.TaskStatuses.Should().NotBeNull();
            filter.TaskStatuses.Should().BeEmpty();
        }

        [Fact]
        public void Ctor_ShouldCopy_Statuses_WhenProvided()
        {
            // Arrange
            var statuses = new[] { TaskItemStatus.NotStarted, TaskItemStatus.InProgress };

            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, statuses: statuses);

            // Assert
            filter.TaskStatuses.Should().ContainInOrder(statuses);
        }

        [Fact]
        public void Ctor_ShouldSet_Orderings_ToEmpty_WhenNull()
        {
            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, orderings: null);

            // Assert
            filter.Orderings.Should().NotBeNull();
            filter.Orderings.Should().BeEmpty();
        }

        [Fact]
        public void Ctor_ShouldThrow_WhenOrderings_ContainsNullElement()
        {
            // Arrange
            var orderings = new Ordering<TaskOrdering>?[]
            {
                Ord(TaskOrdering.Title, OrderDirection.Asc),
                null
            };

            // Act
            Action act = () => new TaskFilter(page: 1, pageSize: 10, orderings: orderings!);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Orderings cannot be null or duplicated in the passed list.");
        }

        [Fact]
        public void Ctor_ShouldThrow_WhenOrderings_Contains_DuplicateField_SameDirection()
        {
            // Arrange
            var orderings = new[]
            {
                Ord(TaskOrdering.Title, OrderDirection.Asc),
                Ord(TaskOrdering.Title, OrderDirection.Asc)
            };

            // Act
            Action act = () => new TaskFilter(page: 1, pageSize: 10, orderings: orderings);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Orderings cannot be null or duplicated in the passed list.");
        }

        [Fact]
        public void Ctor_ShouldThrow_WhenOrderings_Contains_DuplicateField_DifferentDirection()
        {
            // Arrange
            var orderings = new[]
            {
                Ord(TaskOrdering.Title, OrderDirection.Asc),
                Ord(TaskOrdering.Title, OrderDirection.Desc)
            };

            // Act
            Action act = () => new TaskFilter(page: 1, pageSize: 10, orderings: orderings);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Orderings cannot be null or duplicated in the passed list.");
        }

        [Fact]
        public void Ctor_ShouldAccept_Distinct_Orderings()
        {
            // Arrange
            var orderings = new[]
            {
                Ord(TaskOrdering.Title, OrderDirection.Asc),
                Ord(TaskOrdering.Status, OrderDirection.Desc),
                Ord(TaskOrdering.Created, OrderDirection.Asc),
                Ord(TaskOrdering.Description, OrderDirection.Desc),
            };

            // Act
            var filter = new TaskFilter(page: 2, pageSize: 25, orderings: orderings);

            // Assert
            filter.Orderings.Should().HaveCount(4);
            filter.Orderings.Select(o => o.Field).Should().OnlyHaveUniqueItems();
            filter.Orderings.Should().ContainInOrder(orderings);
        }

        [Fact]
        public void Ctor_ShouldPropagate_Pagination_From_BaseClass()
        {
            // Arrange
            var page = 3;
            var pageSize = 50;

            // Act
            var filter = new TaskFilter(page, pageSize);

            // Assert
            filter.Page.Should().Be(page);
            filter.PageSize.Should().Be(pageSize);
        }

        [Fact]
        public void Ctor_ShouldAllow_EmptyEverything()
        {
            // Act
            var filter = new TaskFilter(page: 1, pageSize: 10, searchTerm: null, statuses: null, orderings: null);

            // Assert
            filter.SearchTerm.Should().BeNull();
            filter.TaskStatuses.Should().BeEmpty();
            filter.Orderings.Should().BeEmpty();
        }

        [Fact]
        public void Ctor_ShouldLowercase_SearchTerm_With_Trimming_Internal_Spaces()
        {
            // Arrange
            var search = "  Alpha  Beta ";

            // Act
            var filter = new TaskFilter(1, 10, search);

            // Assert
            filter.SearchTerm.Should().Be("alpha  beta");
        }
    }
}
