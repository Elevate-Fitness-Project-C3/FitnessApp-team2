using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.DeleteBodyMeasurement.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.DeleteBodyMeasurement.Handlers
{
    public class DeleteBodyMeasurementCommandHandler
        :IRequestHandler<DeleteBodyMeasurementCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

    public DeleteBodyMeasurementCommandHandler(
        IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
        IUnitOfWork unitOfWork)
    {
        _bodyMeasurementRepository = bodyMeasurementRepository;
    }

    public async Task<RequestResponse<bool>> Handle(
        DeleteBodyMeasurementCommand request,
        CancellationToken cancellationToken)
    {
        var measurement = await _bodyMeasurementRepository.GetAll().FirstOrDefaultAsync(bodyMeasurement=>bodyMeasurement.MeasurementId== request.MeasurementId);

        if (measurement is null || measurement.UserId != request.UserId)
        {
                return RequestResponse<bool>.Fail("Body measurement not found.", 404);   
        }

        _bodyMeasurementRepository.Delete(measurement);

        var IsDeleted=(await _bodyMeasurementRepository.SaveChangesAsync(cancellationToken))>0;

            return RequestResponse<bool>.Ok(IsDeleted);
        
    }
}
}
