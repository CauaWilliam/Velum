using Velum.Application.UseCases.Medication.dto.Get;

namespace Velum.Application.Interfaces.UseCases.Medication;

public interface IGetMedicationsByPatientUseCase
{
    Task<IReadOnlyList<GetMedicationResponseDto>> GetByPatientIdAsync(Guid patientId, Guid userId);
}
