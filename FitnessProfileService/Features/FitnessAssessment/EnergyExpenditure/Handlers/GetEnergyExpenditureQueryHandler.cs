using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Features.FitnessAssessment.Common.Services;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.DTOs;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Enums;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Handlers
{
    public class GetEnergyExpenditureQueryHandler
    : IRequestHandler<GetEnergyExpenditureQuery, RequestResponse<EnergyExpenditureDto>>
    {
        private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;
        private readonly IFitnessAssessmentCalculator _calculator;

        public GetEnergyExpenditureQueryHandler(
            IGenericRepository<FitnessProfile> fitnessProfileRepository,
            IFitnessAssessmentCalculator calculator)
        {
            _fitnessProfileRepository = fitnessProfileRepository;
            _calculator = calculator;
        }

        public async Task<RequestResponse<EnergyExpenditureDto>> Handle(
            GetEnergyExpenditureQuery request,
            CancellationToken cancellationToken)
        {
            var profileData = await _fitnessProfileRepository
                .GetAll()
                        .AsNoTracking()
            .Where(p => p.UserId == request.UserId)
            .Select(p => new
            {
                p.OnboardingStatus,
                p.Gender,
                p.DateOfBirth,
                p.ActivityLevel,

                LatestMeasurement = p.BodyMeasurements
                    .OrderByDescending(m => m.RecordedAt)
                    .ThenByDescending(m => m.MeasurementId)
                    .Select(m => new
                    {
                        m.WeightKg,
                        m.HeightCm
                    })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

            // Validations
            if (profileData is null)
                return RequestResponse<EnergyExpenditureDto>.Fail(
                    "Fitness profile not found.", 404);

            string? unavailableReason = null;

            if (profileData.OnboardingStatus != OnboardingStatus.Completed)
                unavailableReason = "Fitness onboarding is not completed.";
            else if (profileData.DateOfBirth is null)
                unavailableReason = "Date of birth is missing.";
            else if (profileData.Gender is null || !Enum.IsDefined(profileData.Gender.Value))
                unavailableReason = "Gender is not supported.";
            else if (profileData.ActivityLevel is null || !Enum.IsDefined(profileData.ActivityLevel.Value))
                unavailableReason = "Physical activity level is not supported.";
            else if (profileData.LatestMeasurement is null)
                unavailableReason = "Body measurements are missing.";

            if (unavailableReason is not null)
            {
                return RequestResponse<EnergyExpenditureDto>.Ok(
                    new EnergyExpenditureDto
                    {
                        Status = EnergyExpenditureStatus.Unavailable,
                        UnavailableReason = unavailableReason
                    });
            }
            //age
            var age = _calculator.CalculateAge(profileData.DateOfBirth.Value);//checked

            if (age is null || age < 18)
            {
                return RequestResponse<EnergyExpenditureDto>.Ok(
                    new EnergyExpenditureDto
                    {
                        Status = EnergyExpenditureStatus.Unavailable,
                        UnavailableReason = "Energy expenditure assessment is only supported for adults with a valid date of birth."
                    });
            }

            var measurement = profileData.LatestMeasurement!;


            //BMR Calculation
            var bmr = _calculator.CalculateBMR(
                measurement.WeightKg,
                measurement.HeightCm,
                age.Value,
                profileData.Gender.Value);//checked

            if (bmr is null || bmr <= 0)
            {
                return RequestResponse<EnergyExpenditureDto>.Ok(
                    new EnergyExpenditureDto
                    {
                        Status = EnergyExpenditureStatus.Unavailable,
                        UnavailableReason = "BMR calculation is unavailable."
                    });
            }

            //TDEE Calculation
            var tdee = _calculator.CalculateTDEE(
                bmr.Value,
                profileData.ActivityLevel.Value);//checked

            if (tdee is null || tdee <= 0)
                return RequestResponse<EnergyExpenditureDto>.Ok(
                    new EnergyExpenditureDto
                    {
                        Status = EnergyExpenditureStatus.Unavailable,
                        UnavailableReason = "TDEE calculation is unavailable."
                    });


            return RequestResponse<EnergyExpenditureDto>.Ok(
                new EnergyExpenditureDto
                {
                    CalculatedAt = DateTimeOffset.UtcNow,
                    BMR = bmr.Value,
                    TDEE = tdee.Value,
                    Status = EnergyExpenditureStatus.Available
                });
        }
    }
}
