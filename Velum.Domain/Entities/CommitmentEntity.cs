namespace Velum.Domain.Entities;

public class CommitmentEntity
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public PatientEntity Patient { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public Guid CreateByUserId { get; private set; }
    public DateTime Time { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    public CommitmentEntity() { }

    public CommitmentEntity(Guid patientId, string name, Guid createByUserId, DateTime time)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Name = name;
        CreateByUserId = createByUserId;
        Time = time;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public CommitmentEntity(Guid patientId, PatientEntity patient, string name, Guid createByUserId, DateTime time)
        : this(patientId, name, createByUserId, time)
    {
        Patient = patient;
    }

    public void Update(string name, DateTime time)
    {
        Name = name;
        Time = time;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
