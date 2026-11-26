using Velum.Application.UseCases.Patient.dto.GetAllPatients;
using Velum.Domain.Entities;

namespace Velum.Application.Interfaces.UseCases.Patient;

public interface IGetAllPatientUseCase
{
    public Task<IReadOnlyList<GetAllPatientResponseDto>> GetAllAsync(Guid consumerId,  int pageNumber, int pageSize);
}