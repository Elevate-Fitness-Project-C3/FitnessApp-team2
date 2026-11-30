using Microsoft.EntityFrameworkCore;
using NutritionService.Domain.Entities;
using NutritionService.Domain.Repositories;

namespace NutritionService.Persistence.Repositories;

public sealed class MealRepository : IMealRepository
{
    private readonly NutritionDbContext _context;

    public MealRepository(NutritionDbContext context)
    {
        _context = context;
    }

    public Task<Meal?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Meals
            .SingleOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task<Meal?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Meals
            .SingleOrDefaultAsync(m => m.Id == id && m.IsActive, cancellationToken);
    }

    public async Task<IReadOnlyList<Meal>> GetActiveMealsAsync(string? searchTerm, CancellationToken cancellationToken)
    {
        return await _context.Meals
            .Where(m => m.IsActive)
            .Where(m => string.IsNullOrWhiteSpace(searchTerm) || m.Name.Contains(searchTerm))
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(Meal meal)
    {
        _context.Meals.Add(meal);
    }
}
