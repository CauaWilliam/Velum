using FluentAssertions;
using Velum.Domain.Entities;

namespace Velum.Tests.Unit.Entities;

public class PatientEntityTests
{
    [Fact]
    public void Constructor_ShouldInitializeProperties_WhenParametersAreValid()
    {
        // Arrange
        const string name = "Dona Maria";
        var consumerId = Guid.NewGuid();
        const string observations = "Diabética e hipertensa";

        // Act
        var patient = new PatientEntity(name, consumerId, observations);

        // Assert
        patient.Id.Should().NotBeEmpty();
        patient.Name.Should().Be(name);
        patient.ConsumerId.Should().Be(consumerId);
        patient.Observations.Should().Be(observations);
        patient.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        patient.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        patient.Medications.Should().NotBeNull().And.BeEmpty();
        patient.Commitments.Should().NotBeNull().And.BeEmpty();
        patient.Caregivers.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldInitializeEmptyProperties_WhenUsingParameterlessConstructor()
    {
        // Act
        var patient = new PatientEntity();

        // Assert
        patient.Id.Should().BeEmpty();
        patient.Name.Should().BeNull();
        patient.Observations.Should().BeNull();
        patient.Medications.Should().NotBeNull().And.BeEmpty();
        patient.Commitments.Should().NotBeNull().And.BeEmpty();
        patient.Caregivers.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void MedicationEntity_Constructor_ShouldInitializeProperties()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", Guid.NewGuid(), "Obs");
        const string name = "Losartana";
        var createByUserId = Guid.NewGuid();
        const decimal dosage = 50m;

        // Act
        var medication = new MedicationEntity(patientId, patient, name, createByUserId, dosage);

        // Assert
        medication.Id.Should().NotBeEmpty();
        medication.PatientId.Should().Be(patientId);
        medication.Patient.Should().Be(patient);
        medication.Name.Should().Be(name);
        medication.CreateByUserId.Should().Be(createByUserId);
        medication.Dosage.Should().Be(dosage);
        medication.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        medication.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void CommitmentEntity_Constructor_ShouldInitializeProperties()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", Guid.NewGuid(), "Obs");
        const string name = "Consulta Cardiologista";
        var createByUserId = Guid.NewGuid();
        var time = DateTime.UtcNow.AddDays(3);

        // Act
        var commitment = new CommitmentEntity(patientId, patient, name, createByUserId, time);

        // Assert
        commitment.Id.Should().NotBeEmpty();
        commitment.PatientId.Should().Be(patientId);
        commitment.Patient.Should().Be(patient);
        commitment.Name.Should().Be(name);
        commitment.CreateByUserId.Should().Be(createByUserId);
        commitment.Time.Should().Be(time);
        commitment.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        commitment.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
    }
}
