namespace Velum.Application.Interfaces.UseCases.Patient;

public interface IDeletePatientUseCase
{
    Task HandleAsync(Guid patientId, Guid userId);
}
