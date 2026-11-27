namespace Velum.Application.UseCases.Patient.dto.GetAllPatients;

public class GetPatientResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Observations { get; set; }
    public Guid ConsumerId { get; set; }
    public IEnumerable<GetAllPatientCaregiversDto> Caregivers { get; set; } = Enumerable.Empty<GetAllPatientCaregiversDto>();
    public IEnumerable<GetAllPatientMedicationDto> Medications { get; set; } = Enumerable.Empty<GetAllPatientMedicationDto>();
    public IEnumerable<GetAllPatientCommitmentDto> Commitments { get; set; } = Enumerable.Empty<GetAllPatientCommitmentDto>();
}
