using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Repositories.Interfaces;
using TrainingService.Workout.Entities;

namespace TrainingService.Features.Workouts.Get
{
    public record GetWorkoutsQuery(
        string? Difficulty = null,
        string? Search = null,
        int? Page = null,
        int? PageSize = null
    ) : IRequest<List<GetWorkoutByIdQueryDTO>>;

    public class GetWorkoutsQueryHandler
        : IRequestHandler<GetWorkoutsQuery, List<GetWorkoutByIdQueryDTO>>
    {
        private readonly IGenericRepository<Workout.Entities.Workout> _repository;

        public GetWorkoutsQueryHandler(
            IGenericRepository<Workout.Entities.Workout> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetWorkoutByIdQueryDTO>> Handle(
            GetWorkoutsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(request.Difficulty))
            {
                var diff = request.Difficulty.Trim();
                query = query.Where(w => w.Difficulty == diff);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(w => w.Title.Contains(search) || w.Description.Contains(search));
            }

            query = query.OrderBy(w => w.Id);

            // Optional pagination support
            if (request.Page.HasValue && request.PageSize.HasValue && request.Page.Value > 0 && request.PageSize.Value > 0)
            {
                query = query.Skip((request.Page.Value - 1) * request.PageSize.Value).Take(request.PageSize.Value);
            }

            // Direct projection via Select without eager Include overhead
            return await query
                .Select(w => new GetWorkoutByIdQueryDTO
                {
                    Id = w.Id,
                    Title = w.Title,
                    Description = w.Description,
                    Difficulty = w.Difficulty,
                    EstimatedDurationMinutes = w.EstimatedDurationMinutes,
                    Exercises = w.WorkoutExercises
                        .OrderBy(we => we.OrderIndex)
                        .Select(we => new WorkoutExerciseDetailsDTO
                        {
                            Id = we.Id,
                            ExerciseId = we.ExerciseId,
                            ExerciseName = we.Exercise != null ? we.Exercise.Name : string.Empty,
                            OrderIndex = we.OrderIndex,
                            Sets = we.Sets,
                            Reps = we.Reps,
                            DurationSeconds = we.DurationSeconds,
                            RestTimeSeconds = we.RestTimeSeconds
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
