using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.RecordBodyMeasurements.Commands;
using FitnessProfileService.Features.RecordBodyMeasurements.Queries;
using MediatR;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Handlers
{
    public class RecordBodyMeasurementCommandHandler :
                IRequestHandler<RecordBodyMeasurementCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;
        private readonly IMediator _mediator;

        public RecordBodyMeasurementCommandHandler(IGenericRepository<BodyMeasurement> bodyMeasurementRepository, IMediator mediator)
        {
            _bodyMeasurementRepository = bodyMeasurementRepository;
            _mediator = mediator;
        }


       public async Task<RequestResponse<bool>> Handle(RecordBodyMeasurementCommand request, CancellationToken cancellationToken)
        {
            var hasRecentMeasurementResponse = await _mediator.Send(
               new HasRecentMeasurementQuery(request.UserId),
               cancellationToken);
            if (hasRecentMeasurementResponse is null || !hasRecentMeasurementResponse.Success)
            {
                return new RequestResponse<bool>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = "Failed to check for recent measurements.",
                    Data = false
                };
            }
            if (hasRecentMeasurementResponse.Data)
            {
                return RequestResponse<bool>.Ok
                (
                    statusCode: 409,
                    message: "A measurement has already been recorded within the last 24 hours.",
                    data: false
                );
            }

            var bodyMeasurement = new BodyMeasurement
            {
                UserId = request.UserId,
                HeightCm = request.HeightCm,
                WeightKg = request.WeightKg,
                RecordedAt = DateTime.UtcNow
            };

            _bodyMeasurementRepository.Add(bodyMeasurement);
            var isSaved = await _bodyMeasurementRepository.SaveChangesAsync(cancellationToken) > 0;

            if (!isSaved)
            {
                return new RequestResponse<bool>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = "Failed to record body measurement.",
                    Data = false
                };
            }

            return RequestResponse<bool>.Ok(
                statusCode: 201,
                message: "Body measurement recorded successfully.",
                data: true);
        }
    }
}
