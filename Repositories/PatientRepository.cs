using Microsoft.EntityFrameworkCore;
using task10.Context;
using task10.Models;

namespace task10.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly HospitalContext _context;

    public PatientRepository(HospitalContext context)
    {
        _context = context;
    }

    public async Task<Patient?> GetPatientWithPrescriptionsAsync(int patientId)
    {
        return await _context.Patients
            .Include(p => p.Prescriptions.Where(pr => pr.Status == "Active"))
                .ThenInclude(pr => pr.IdDoctorNavigation)
            .Include(p => p.Prescriptions)
                .ThenInclude(pr => pr.PrescriptionMedicaments)
                    .ThenInclude(pm => pm.IdMedicamentNavigation)
            .FirstOrDefaultAsync(p => p.IdPatient == patientId);
    }
}
