using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Medication;

public class DeleteMedicationUseCase(
    IMedicationRepository _medicationRepository,
    IPatientRepository _patientRepository
) : IDeleteMedicationUseCase
{
    public async Task HandleAsync(Guid medicationId, Guid userId)
    {
        var medication = await _medicationRepository.FindByIdAsync(medicationId);
        if (medication is null) throw new MedicationNotFound();

        var patient = await _patientRepository.FindByIdAsync(medication.PatientId);
        if (patient is null) throw new PatientNotFound();

        if (patient.ConsumerId != userId) throw new UserDontHavePermission();

        await _medicationRepository.DeleteAsync(medication);
    }
}
