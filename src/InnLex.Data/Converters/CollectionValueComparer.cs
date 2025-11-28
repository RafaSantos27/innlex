using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InnLex.Data.Converters
{
    public class CollectionValueComparer<T> : ValueComparer<ICollection<T>>
    {
        public CollectionValueComparer() : base(
            (c1, c2) => (c1 ?? new List<T>()).SequenceEqual(c2 ?? new List<T>()),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v == null ? 0 : v.GetHashCode())),
            c => c.ToHashSet()
        )
        { }
    }
}
