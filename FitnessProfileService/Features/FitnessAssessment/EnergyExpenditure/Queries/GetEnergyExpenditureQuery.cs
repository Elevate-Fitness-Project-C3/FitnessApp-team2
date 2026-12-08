using FitnessProfileService.Common.Responses;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.DTOs;
using MediatR;

namespace FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Queries
{
    public record GetEnergyExpenditureQuery(Guid UserId)
        : IRequest<RequestResponse<EnergyExpenditureDto>>;
    
}
