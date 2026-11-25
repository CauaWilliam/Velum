using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Medication;

public class CreateMedicationUseCase(
    IValidator<CreateMedicationDto> _validator,
    IPatientRepository _patientRepository,
    IMedicationRepository _medicationRepository
) : ICreateMedicationUseCase
{
    public async Task<CreateMedicationResponseDto> HandleAsync(CreateMedicationDto data, Guid userId)
    {
        var validationResult = await _validator.ValidateAsync(data);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var patient = await _patientRepository.FindByIdAsync(data.PatientId);
        if (patient == null) throw new PatientNotFound();

        var isOwner = patient.ConsumerId == userId;
        var isAssignedCaregiver = patient.Caregivers.Any(c => c.Id == userId);

        if (!isOwner && !isAssignedCaregiver)
        {
            throw new UserDontHavePermission();
        }

        var medication = new MedicationEntity(patient.Id, data.Name, userId, data.Dosage);
        var created = await _medicationRepository.CreateAsync(medication);

        return new CreateMedicationResponseDto
        {
            Id = created.Id,
            PatientId = created.PatientId,
            Name = created.Name,
            Dosage = created.Dosage,
            CreatedAt = created.CreatedAt
        };
    }
}
