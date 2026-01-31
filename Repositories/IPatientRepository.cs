using task10.Models;

namespace task10.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetPatientWithPrescriptionsAsync(int patientId);
}
