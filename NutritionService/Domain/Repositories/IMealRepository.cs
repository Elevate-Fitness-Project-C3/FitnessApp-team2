using NutritionService.Domain.Entities;

namespace NutritionService.Domain.Repositories;

public interface IMealRepository
{
    Task<Meal?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Meal?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Meal>> GetActiveMealsAsync(string? searchTerm, CancellationToken cancellationToken);

    void Add(Meal meal);
}
