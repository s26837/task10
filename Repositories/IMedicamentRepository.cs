using task10.Models;

namespace task10.Repositories;

public interface IMedicamentRepository
{
    Task<Medicament?> GetMedicamentAsync(int medicamentId);
    Task UpdateMedicamentStockAsync(int medicamentId, int quantity);
    Task SaveChangesAsync();
}
