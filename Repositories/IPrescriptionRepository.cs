using task10.Models;

namespace task10.Repositories;

public interface IPrescriptionRepository
{
    Task<Prescription?> GetPrescriptionWithDetailsAsync(int prescriptionId);
    Task UpdatePrescriptionStatusAsync(int prescriptionId, string status, DateTime? completionDate);
    Task<bool> PrescriptionExistsAsync(int prescriptionId);
}
