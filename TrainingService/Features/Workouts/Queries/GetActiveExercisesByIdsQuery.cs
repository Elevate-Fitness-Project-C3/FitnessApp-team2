using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.Workouts.Queries
{
    public record ExerciseCatalogItemDto(
        Guid Id,
        string Name,
        bool IsActive,
        TrackingType TrackingType
    );

    public record GetActiveExercisesByIdsQuery(IReadOnlyList<Guid> ExerciseIds)
        : IRequest<Dictionary<Guid, ExerciseCatalogItemDto>>;

    public class GetActiveExercisesByIdsQueryHandler
        : IRequestHandler<GetActiveExercisesByIdsQuery, Dictionary<Guid, ExerciseCatalogItemDto>>
    {
        private readonly IGenericRepository<Exercise> _exerciseRepository;

        public GetActiveExercisesByIdsQueryHandler(IGenericRepository<Exercise> exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task<Dictionary<Guid, ExerciseCatalogItemDto>> Handle(
            GetActiveExercisesByIdsQuery request,
            CancellationToken cancellationToken)
        {
            var distinctIds = request.ExerciseIds.Distinct().ToList();

            return await _exerciseRepository.GetAll()
                .Where(e => distinctIds.Contains(e.Id) && e.IsActive)
                .Select(e => new ExerciseCatalogItemDto(
                    e.Id,
                    e.Name,
                    e.IsActive,
                    e.TrackingType
                ))
                .ToDictionaryAsync(e => e.Id, cancellationToken);
        }
    }
}
