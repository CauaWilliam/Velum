namespace Velum.Application.Interfaces.UseCases.Medication;

public interface IDeleteMedicationUseCase
{
    Task HandleAsync(Guid medicationId, Guid userId);
}
