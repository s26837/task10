using Microsoft.EntityFrameworkCore;
using task10.Context;
using task10.Models;

namespace task10.Repositories;

public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly HospitalContext _context;

    public PrescriptionRepository(HospitalContext context)
    {
        _context = context;
    }

    public async Task<Prescription?> GetPrescriptionWithDetailsAsync(int prescriptionId)
    {
        return await _context.Prescriptions
            .Include(p => p.PrescriptionMedicaments)
                .ThenInclude(pm => pm.IdMedicamentNavigation)
            .FirstOrDefaultAsync(p => p.IdPrescription == prescriptionId);
    }

    public async Task UpdatePrescriptionStatusAsync(int prescriptionId, string status, DateTime? completionDate)
    {
        var prescription = await _context.Prescriptions.FindAsync(prescriptionId);
        if (prescription != null)
        {
            prescription.Status = status;
            if (status == "Completed" && completionDate.HasValue)
            {
                prescription.Date = completionDate.Value;
            }
        }
    }

    public async Task<bool> PrescriptionExistsAsync(int prescriptionId)
    {
        return await _context.Prescriptions.AnyAsync(p => p.IdPrescription == prescriptionId);
    }
}
