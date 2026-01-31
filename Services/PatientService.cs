using task10.DTOs;
using task10.Repositories;

namespace task10.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<PatientPrescriptionSummaryDto?> GetPatientPrescriptionSummaryAsync(int patientId)
    {
        var patient = await _patientRepository.GetPatientWithPrescriptionsAsync(patientId);
        
        if (patient == null)
            return null;

        var age = patient.Birthdate.HasValue 
            ? DateTime.Now.Year - patient.Birthdate.Value.Year 
            : 0;

        var activePrescriptions = patient.Prescriptions
            .Where(p => p.Status == "Active")
            .OrderByDescending(p => p.DueDate)
            .Select(p => new PrescriptionSummaryDto
            {
                PrescriptionId = p.IdPrescription,
                IssuedDate = p.Date?.ToString("yyyy-MM-dd") ?? string.Empty,
                DueDate = p.DueDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                DaysRemaining = p.DueDate.HasValue 
                    ? (p.DueDate.Value - DateTime.Now).Days 
                    : 0,
                Doctor = new DoctorDto
                {
                    Name = p.IdDoctorNavigation?.Name ?? string.Empty,
                    Specialization = p.IdDoctorNavigation?.Specialization ?? string.Empty
                },
                Medications = p.PrescriptionMedicaments.Select(pm => new MedicationDto
                {
                    Name = pm.IdMedicamentNavigation?.Name ?? string.Empty,
                    Category = pm.IdMedicamentNavigation?.Type ?? string.Empty,
                    Dosage = pm.Dose?.ToString() ?? "0",
                    Frequency = ParseFrequencyFromDetails(pm.Details),
                    Instructions = ParseInstructionsFromDetails(pm.Details)
                }).ToList()
            }).ToList();

        return new PatientPrescriptionSummaryDto
        {
            PatientId = patient.IdPatient,
            PatientName = $"{patient.FirstName} {patient.LastName}",
            Age = age,
            InsuranceProvider = null,//ToDO: do something about this
            ActivePrescriptions = activePrescriptions
        };
    }

    private string ParseFrequencyFromDetails(string? details)
    {
        if (string.IsNullOrEmpty(details))
            return string.Empty;


        var parts = details.Split('|');
        return parts.Length > 0 ? parts[0] : details;
    }

    private string ParseInstructionsFromDetails(string? details)
    {
        if (string.IsNullOrEmpty(details))
            return string.Empty;

        
        var parts = details.Split('|');
        return parts.Length > 1 ? parts[1] : string.Empty;
    }
}
