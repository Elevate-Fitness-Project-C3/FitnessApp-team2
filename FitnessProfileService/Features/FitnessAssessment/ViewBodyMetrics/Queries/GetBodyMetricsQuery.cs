
using FitnessProfileService.Common.Responses;
using FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.DTOs;
using MediatR;

namespace FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Queries
{
    public class GetBodyMetricsQuery : IRequest<RequestResponse<BodyMetricsDto>>
    { 
        public Guid UserId { get; set; }
    }
}
