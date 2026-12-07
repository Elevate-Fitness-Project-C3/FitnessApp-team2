using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.RecordBodyMeasurements.Commands;
using FitnessProfileService.Features.RecordBodyMeasurements.Enums;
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
            var eligibilityResponse = await _mediator.Send(
               new CheckMeasurementEligibilityQuery(request.UserId),
               cancellationToken);
            if (eligibilityResponse is null || !eligibilityResponse.Success||eligibilityResponse.Data == null)
            {
                return  RequestResponse<bool>.Fail
                (                "Failed to check for recent measurements.",500);
            }
            switch (eligibilityResponse.Data.Status)
            {
                case MeasurementEligibilityStatus.OnboardingNotCompleted:
                    return RequestResponse<bool>.Fail(
                        "User has not completed onboarding.",
                        403);

                case MeasurementEligibilityStatus.RecentMeasurementExists:
                    return RequestResponse<bool>.Fail(
                        "A measurement has already been recorded within the last 24 hours.",
                        409);

                case MeasurementEligibilityStatus.Eligible:
                    break;

                default:
                    return RequestResponse<bool>.Fail(
                        "Unknown measurement eligibility status.",
                        500);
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
                return RequestResponse<bool>.Fail(
                    "Failed to record body measurement.", 500);
            }


            return RequestResponse<bool>.Ok(
                statusCode: 201,
                message: "Body measurement recorded successfully.",
                data: true);
        }
    }
}
