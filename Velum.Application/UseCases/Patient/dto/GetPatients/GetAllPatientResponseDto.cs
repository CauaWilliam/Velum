namespace Velum.Application.UseCases.Patient.dto.GetAllPatients;

public class GetAllPatientResponseDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string? Observations { get; init; }
    public Guid ConsumerId { get; init; }
    public IEnumerable<GetAllPatientCaregiversDto> Caregivers { get; init; } = Enumerable.Empty<GetAllPatientCaregiversDto>();
    public IEnumerable<GetAllPatientMedicationDto> Medications { get; init; } = Enumerable.Empty<GetAllPatientMedicationDto>();
    public IEnumerable<GetAllPatientCommitmentDto> Commitments { get; init; } = Enumerable.Empty<GetAllPatientCommitmentDto>();
}

public class GetAllPatientMedicationDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Dosage { get; init; }
}

public class GetAllPatientCommitmentDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public DateTime Time { get; init; }
}

public class GetAllPatientCaregiversDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
}
