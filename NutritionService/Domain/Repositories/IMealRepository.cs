using System.Linq.Expressions;
using NutritionService.Domain.Entities;

namespace NutritionService.Domain.Repositories;

public interface IMealRepository
{
    Task<Meal?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<TResult?> GetActiveByIdAsync<TResult>(
        Guid id,
        Expression<Func<Meal, TResult>> selector,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TResult>> GetActiveMealsAsync<TResult>(
        string? searchTerm,
        Expression<Func<Meal, TResult>> selector,
        CancellationToken cancellationToken);

    void Add(Meal meal);
}
