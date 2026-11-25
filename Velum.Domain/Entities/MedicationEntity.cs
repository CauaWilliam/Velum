namespace Velum.Domain.Entities;

public class MedicationEntity
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public PatientEntity Patient { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public Guid CreateByUserId { get; private set; }
    public decimal Dosage { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    
    public MedicationEntity() { }

    public MedicationEntity(Guid patientId, string name, Guid createByUserId, decimal dosage)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Name = name;
        CreateByUserId = createByUserId;
        Dosage = dosage;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public MedicationEntity(Guid patientId, PatientEntity patient, string name, Guid createByUserId, decimal dosage)
        : this(patientId, name, createByUserId, dosage)
    {
        Patient = patient;
    }

    public void Update(string name, decimal dosage)
    {
        Name = name;
        Dosage = dosage;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
