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
        var measurement = await _bodyMeasurementRepository.GetAll().AsNoTracking()
                .FirstOrDefaultAsync(bodyMeasurement=>bodyMeasurement.MeasurementId== request.MeasurementId&&
                                     bodyMeasurement.UserId== request.UserId);

        if (measurement is null  )
        {
                return RequestResponse<bool>.Fail("Body measurement not found.", 404);   
        }

        _bodyMeasurementRepository.Delete(measurement);

        var isDeleted=(await _bodyMeasurementRepository.SaveChangesAsync(cancellationToken))>0;

            if (!isDeleted)
            {
                return RequestResponse<bool>.Fail(
                    "Failed to delete body measurement.", 500);
            }

            return RequestResponse<bool>.Ok(
                data: true,
                message: "Body measurement deleted successfully.");

        }
}
}
