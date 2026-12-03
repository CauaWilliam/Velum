namespace Velum.Application.Interfaces.UseCases.Caregiver;

public interface IDeleteCaregiverUseCase
{
    Task HandleAsync(Guid caregiverId, Guid userId);
}
