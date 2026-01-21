namespace TaskManagement.Domain.Base.Ordering
{
    /// <summary>
    /// Represents a single ordering definition that specifies
    /// the field to sort by and the sort direction.
    /// </summary>
    /// <typeparam name="TEnum">specific entity enum for ordering</typeparam>
    public class Ordering<TEnum> where TEnum : Enum
    {
        public required OrderDirection Direction { get; init; }

        public required TEnum Field { get; init; }
    }
}
