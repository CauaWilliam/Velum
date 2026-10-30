
namespace Velum.Domain.Entities;

public class PatientEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Guid ConsumerId { get; private set; }
    public ConsumerEntity Consumer { get; private set; } = null;
    public string? Observations { get; private set; }
    public ICollection<MedicationEntity> Medications {get; private set;} = new List<MedicationEntity>();
    public ICollection<CommitmentEntity> Commitments {get; private set;} = new List<CommitmentEntity>();
    public ICollection<CaregiverEntity> Caregivers { get; private set; } = new List<CaregiverEntity>();
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    public PatientEntity(){}

    public PatientEntity(string name, Guid consumerId, string observations)
    {
        Id = Guid.NewGuid();
        Name = name;
        ConsumerId = consumerId;
        Observations = observations;
        Medications = new List<MedicationEntity>();
        Commitments = new List<CommitmentEntity>();
        Caregivers = new List<CaregiverEntity>();
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public class MedicationEntity
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public PatientEntity Patient { get; private set; } = null;
    public string Name { get; private set; }
    public Guid CreateByUserId { get; private set; }
    public decimal Dosage {get; private set;}
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    
    public MedicationEntity(){}

    public MedicationEntity(Guid patientId, PatientEntity patient, string name, Guid createByUserId, decimal dosage)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Patient = patient;
        Name = name;
        CreateByUserId = createByUserId;
        Dosage = dosage;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public class CommitmentEntity
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public PatientEntity Patient { get; private set; } = null;
    public string Name { get; private set; }
    public Guid CreateByUserId { get; private set;}
    public DateTime Time { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    public  CommitmentEntity(){}

    public CommitmentEntity(Guid patientId, PatientEntity patient, string name, Guid createByUserId, DateTime time)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        Patient = patient;
        Name = name;
        CreateByUserId = createByUserId;
        Time = time;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}