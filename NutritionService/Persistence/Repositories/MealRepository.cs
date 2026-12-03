using System.Linq.Expressions;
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

    public Task<TResult?> GetActiveByIdAsync<TResult>(
        Guid id,
        Expression<Func<Meal, TResult>> selector,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selector);

        return _context.Meals
            .AsNoTracking()
            .Where(m => m.Id == id && m.IsActive)
            .Select(selector)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TResult>> GetActiveMealsAsync<TResult>(
        string? searchTerm,
        Expression<Func<Meal, TResult>> selector,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selector);

        var query = _context.Meals
            .AsNoTracking()
            .Where(m => m.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(m => m.Name.Contains(searchTerm));
        }

        return await query
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Id)
            .Select(selector)
            .ToListAsync(cancellationToken);
    }

    public void Add(Meal meal)
    {
        _context.Meals.Add(meal);
    }
}
