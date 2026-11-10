using Velum.Application.UseCases.Medication.dto.Create;

namespace Velum.Application.Interfaces.UseCases.Medication;

public interface ICreateMedicationUseCase
{
    Task<CreateMedicationResponseDto> HandleAsync(CreateMedicationDto data, Guid userId);
}
