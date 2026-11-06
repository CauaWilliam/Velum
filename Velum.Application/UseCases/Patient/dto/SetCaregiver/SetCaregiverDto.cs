namespace Velum.Application.UseCases.Patient.dto.SetCaregiver;

public class SetCaregiverDto
{
    public Guid PatientId { get; set; }
    public Guid CaregiverId { get; set; }
}