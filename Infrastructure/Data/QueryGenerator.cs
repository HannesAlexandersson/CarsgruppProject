using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : BaseEntity
{
    public static IQueryable<T> CreateQuery(IQueryable<T> predicate, ISpecification<T> specification)
    {
        if (specification.Predicate is not null)
        {
            predicate = predicate.Where(specification.Predicate); // c => c.Name.Contains('Volvo')
        }

        if (specification.OrderByAscending is not null)
        {
            predicate = predicate.OrderBy(specification.OrderByAscending); // c => c.Price
        }

        if (specification.OrderByDescending is not null)
        {
            predicate = predicate.OrderByDescending(specification.OrderByDescending);
        }

        predicate = specification.Includes.Aggregate(predicate, (current, include) => current.Include(include));
        predicate = specification.ThenIncludes.Aggregate(predicate, (current, include) => current.Include(include));

        return predicate;
    }
}
