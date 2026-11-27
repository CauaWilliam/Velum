using Velum.Application.UseCases.Medication.dto.Get;

namespace Velum.Application.Interfaces.UseCases.Medication;

public interface IGetMedicationByIdUseCase
{
    Task<GetMedicationResponseDto> GetByIdAsync(Guid medicationId, Guid userId);
}
