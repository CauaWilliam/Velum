
using Velum.Application.Functions.Errors;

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

    public bool HasAcess(Guid userId) => ConsumerId == userId || Caregivers.Any(c => c.Id == userId);

    public void EnsureAcess(Guid userId)
    {
        if (!HasAcess(userId)) throw new UserDontHavePermission();
    }
}
