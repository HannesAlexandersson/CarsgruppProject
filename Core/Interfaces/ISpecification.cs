using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T>
{

    Expression<Func<T, bool>>? Predicate { get; }

    Expression<Func<T, object>>? OrderByAscending { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }

    List<Expression<Func<T, object>>> Includes { get; }
    // Nästlade join frågor (thenInclude)
    // "Addresses.PostalCode.City"
    List<string> ThenIncludes { get; }
}
