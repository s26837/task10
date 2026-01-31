using Microsoft.EntityFrameworkCore;
using task10.Context;
using task10.Models;

namespace task10.Repositories;

public class MedicamentRepository : IMedicamentRepository
{
    private readonly HospitalContext _context;

    public MedicamentRepository(HospitalContext context)
    {
        _context = context;
    }

    public async Task<Medicament?> GetMedicamentAsync(int medicamentId)
    {
        return await _context.Medicaments.FindAsync(medicamentId);
    }

    public async Task UpdateMedicamentStockAsync(int medicamentId, int quantity)
    {
        var medicament = await _context.Medicaments.FindAsync(medicamentId);
        if (medicament != null)
        {
            medicament.Stock = (medicament.Stock ?? 0) - quantity;
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
