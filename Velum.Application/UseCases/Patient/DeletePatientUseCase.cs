using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Patient;

public class DeletePatientUseCase(
    IPatientRepository _patientRepository
) : IDeletePatientUseCase
{
    public async Task HandleAsync(Guid patientId, Guid userId)
    {
        var patient = await _patientRepository.FindByIdAsync(patientId);
        if (patient is null) throw new PatientNotFound();

        if (patient.ConsumerId != userId) throw new UserDontHavePermission();

        await _patientRepository.DeleteAsync(patient);
    }
}
