using task10.DTOs;

namespace task10.Services;

public interface IPatientService
{
    Task<PatientPrescriptionSummaryDto?> GetPatientPrescriptionSummaryAsync(int patientId);
}
