using System.Linq.Expressions;
using FluentAssertions;
using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Infrastructure.Extensions;

namespace TaskManagement.Infrastructure.Tests.Extensions
{
    public class QueryableExtensionsExceptionTests
    {
        private sealed class Dummy
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public DateTime Created { get; set; }
        }

        private sealed class Other
        {
            public string OtherName { get; set; } = "";
        }

        private enum DummyField
        {
            Name,
            Created
        }

        private static readonly IReadOnlyDictionary<DummyField, LambdaExpression> ValidSelectors =
            new Dictionary<DummyField, LambdaExpression>
            {
                [DummyField.Name] = (Expression<Func<Dummy, string>>)(d => d.Name),
                [DummyField.Created] = (Expression<Func<Dummy, DateTime>>)(d => d.Created),
            };

        private static readonly IReadOnlyList<Ordering<DummyField>> SomeOrderings =
            [
                new() { Field = DummyField.Name, Direction = OrderDirection.Asc }
            ];

        [Fact]
        public void ApplyOrderings_ShouldThrow_WhenSourceIsNull()
        {
            // Arrange
            IQueryable<Dummy> source = null!;
            var orderings = SomeOrderings;

            // Act
            Action act = () => source.ApplyOrderings(orderings, ValidSelectors);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Source cannot be null.");
        }

        [Fact]
        public void ApplyOrderings_ShouldThrow_WhenOrderingsIsNull()
        {
            // Arrange
            var source = new List<Dummy>().AsQueryable();
            IReadOnlyList<Ordering<DummyField>> orderings = null!;

            // Act
            Action act = () => source.ApplyOrderings(orderings, ValidSelectors);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Orderings cannot be null.");
        }

        [Fact]
        public void ApplyOrderings_ShouldThrow_WhenSelectorIsMissingForAField()
        {
            // Arrange
            var source = new List<Dummy>().AsQueryable();

            var partialSelectors = new Dictionary<DummyField, LambdaExpression>
            {
                [DummyField.Name] = (Expression<Func<Dummy, string>>)(d => d.Name)
            };

            var orderings = new List<Ordering<DummyField>>
            {
                new() { Field = DummyField.Created, Direction = OrderDirection.Asc }
            };

            // Act
            Action act = () => source.ApplyOrderings(orderings, partialSelectors);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("No key selector registered for Created.");
        }

        [Fact]
        public void ApplyOrderings_ShouldThrow_WhenSelectorHasWrongParameterType()
        {
            // Arrange
            var source = new List<Dummy>().AsQueryable();
            Expression<Func<Other, string>> wrongSelector = (Other o) => o.OtherName;

            var badSelectors = new Dictionary<DummyField, LambdaExpression>
            {
                [DummyField.Name] = wrongSelector
            };

            var orderings = new List<Ordering<DummyField>>
            {
                new() { Field = DummyField.Name, Direction = OrderDirection.Asc }
            };

            // Act
            Action act = () => source.ApplyOrderings(orderings, badSelectors);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Key selector for Name must be a lambda of type Expression<Func<Dummy, TKey>>.");
        }

        [Fact]
        public void Paginate_ShouldThrow_WhenSourceIsNull()
        {
            // Arrange
            IQueryable<Dummy> source = null!;
            var filter = new PaginatedFilter(page: 1, pageSize: 10);

            // Act
            Action act = () => source.Paginate(filter);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Source cannot be null.");
        }

        [Fact]
        public void Paginate_ShouldThrow_WhenFilterIsNull()
        {
            // Arrange
            var source = new List<Dummy>().AsQueryable();
            PaginatedFilter filter = null!;

            // Act
            Action act = () => source.Paginate(filter);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Filter cannot be null.");
        }
    }
}
