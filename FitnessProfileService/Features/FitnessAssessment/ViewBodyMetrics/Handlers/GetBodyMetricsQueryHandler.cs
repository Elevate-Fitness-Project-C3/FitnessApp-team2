using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.FitnessAssessment.Common.Services;
using FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.DTOs;
using FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Handlers
{
    public class GetBodyMetricsQueryHandler
        : IRequestHandler<GetBodyMetricsQuery, RequestResponse<BodyMetricsDto>>
    {
        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;
        private readonly IFitnessAssessmentCalculator _calculator;

        public GetBodyMetricsQueryHandler(IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
            IFitnessAssessmentCalculator calculator)
        {
            _bodyMeasurementRepository = bodyMeasurementRepository;
            _calculator = calculator;
        }
        public async Task<RequestResponse<BodyMetricsDto>> Handle(GetBodyMetricsQuery request, CancellationToken cancellationToken)
        {
            var measurements = await _bodyMeasurementRepository
                .GetAll()
                .Where(m => m.UserId == request.UserId)
                .OrderByDescending(m => m.RecordedAt)
                .ThenByDescending(m => m.MeasurementId)
                .Take(2)
                .Select(bm => new
                {
                    WeightKg = bm.WeightKg,
                    HeightCm = bm.HeightCm
                })
                .ToListAsync(cancellationToken);

            if (measurements.Count == 0)
            {
                return RequestResponse<BodyMetricsDto>.Fail(
                    "No body measurements found.");
            }

            var latestMeasurement = measurements[0];

            var heightInMeters = latestMeasurement.HeightCm / 100m;

            var bmi = (latestMeasurement.WeightKg /(heightInMeters * heightInMeters));

            var bmiCategory = _calculator.GetBMICategory(bmi);

            decimal? weightChange = measurements.Count == 2
                ? latestMeasurement.WeightKg - measurements[1].WeightKg
                : null;

            var bodyMetrics = new BodyMetricsDto
            {
                BMI = Math.Round(bmi, 2),
                BMICategory = bmiCategory.ToString(),
                WeightChangeKg = weightChange
            };

            return RequestResponse<BodyMetricsDto>.Ok(bodyMetrics);
        }
    }
}
