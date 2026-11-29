using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using TrainingService.Infrastructure.Persistence;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Infrastructure.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TrainingProgramDbContext _context;
        private readonly ConcurrentDictionary<Type, object> _repositories = new();
        private readonly Dictionary<string, List<EntitySnapshot>> _savepoints = new();
        private IDbContextTransaction? _transaction;
        private int _depth = 0;

        private class EntitySnapshot
        {
            public EntityEntry Entry { get; set; } = null!;
            public EntityState State { get; set; }
            public Dictionary<string, object?> Values { get; set; } = new();
        }

        public UnitOfWork(TrainingProgramDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            return (IGenericRepository<TEntity>)_repositories.GetOrAdd(
                typeof(TEntity),
                _ => new GenericRepository<TEntity>(_context));
        }

        public async Task ExecuteAsync(Func<Task> action)
        {
            var isOuterTransaction = _depth == 0;

            if (isOuterTransaction)
            {
                _transaction = await _context.Database.BeginTransactionAsync();
            }

            _depth++;

            try
            {
                await action();

                if (isOuterTransaction)
                {
                    await _context.SaveChangesAsync();
                    await _transaction!.CommitAsync();
                    _savepoints.Clear();
                }
            }
            catch
            {
                if (isOuterTransaction && _transaction != null)
                {
                    await _transaction.RollbackAsync();
                    _context.ChangeTracker.Clear();
                    _savepoints.Clear();
                }

                throw;
            }
            finally
            {
                _depth--;
                if (isOuterTransaction && _transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
        {
            var isOuterTransaction = _depth == 0;

            if (isOuterTransaction)
            {
                _transaction = await _context.Database.BeginTransactionAsync();
            }

            _depth++;

            try
            {
                var result = await action();

                if (isOuterTransaction)
                {
                    await _context.SaveChangesAsync();
                    await _transaction!.CommitAsync();
                    _savepoints.Clear();
                }

                return result;
            }
            catch
            {
                if (isOuterTransaction && _transaction != null)
                {
                    await _transaction.RollbackAsync();
                    _context.ChangeTracker.Clear();
                    _savepoints.Clear();
                }

                throw;
            }
            finally
            {
                _depth--;
                if (isOuterTransaction && _transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddSavePointAsync(string name)
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CreateSavepointAsync(name);
            }

            // Snapshot the ChangeTracker state at this savepoint
            var snapshot = new List<EntitySnapshot>();
            foreach (var entry in _context.ChangeTracker.Entries())
            {
                var values = new Dictionary<string, object?>();
                foreach (var prop in entry.CurrentValues.Properties)
                {
                    values[prop.Name] = entry.CurrentValues[prop];
                }

                snapshot.Add(new EntitySnapshot
                {
                    Entry = entry,
                    State = entry.State,
                    Values = values
                });
            }

            _savepoints[name] = snapshot;
        }

        public async Task RollbackToSavePointAsync(string name)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackToSavepointAsync(name);
            }

            if (_savepoints.TryGetValue(name, out var snapshot))
            {
                var savedEntries = snapshot.ToDictionary(s => s.Entry);

                // 1. Any entity tracked now that was not tracked at savepoint -> Detach
                var currentEntries = _context.ChangeTracker.Entries().ToList();
                foreach (var entry in currentEntries)
                {
                    if (!savedEntries.TryGetValue(entry, out var savedState))
                    {
                        entry.State = EntityState.Detached;
                    }
                    else
                    {
                        // 2. Restore properties and entity state
                        foreach (var (propName, propVal) in savedState.Values)
                        {
                            entry.CurrentValues[propName] = propVal;
                        }
                        entry.State = savedState.State;
                    }
                }

                _savepoints.Remove(name);
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _savepoints.Clear();
        }
    }
}
