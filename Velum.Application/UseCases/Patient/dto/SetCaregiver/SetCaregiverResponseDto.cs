namespace Velum.Application.UseCases.Patient.dto.SetCaregiver;

public class SetCaregiverResponseDto
{
    public Guid PatientId { get; set; }
    public string PatientName { get; set; }
    public Guid CaregiverId { get; set; }
    public string CaregiverName { get; set; }   
}