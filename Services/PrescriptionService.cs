using task10.DTOs;
using task10.Repositories;

namespace task10.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IMedicamentRepository _medicamentRepository;

    public PrescriptionService(
        IPrescriptionRepository prescriptionRepository,
        IMedicamentRepository medicamentRepository)
    {
        _prescriptionRepository = prescriptionRepository;
        _medicamentRepository = medicamentRepository;
    }

    public async Task<UpdatePrescriptionStatusResponse> UpdatePrescriptionStatusAsync(
        UpdatePrescriptionStatusRequest request)
    {
        var response = new UpdatePrescriptionStatusResponse();


        var prescription = await _prescriptionRepository.GetPrescriptionWithDetailsAsync(request.PrescriptionId);
        if (prescription == null)
        {
            response.Success = false;
            response.Message = $"Prescription #{request.PrescriptionId} not found";
            return response;
        }

     
        if (prescription.Status != "Active")
        {
            response.Success = false;
            response.Message = $"Can only update prescriptions with 'Active' status. Current status: {prescription.Status}";
            return response;
        }

  
        if (request.NewStatus == "Completed")
        {
        
            foreach (var pm in prescription.PrescriptionMedicaments)
            {
                var medicament = await _medicamentRepository.GetMedicamentAsync(pm.IdMedicament);
                if (medicament == null || medicament.Stock < pm.Dose)
                {
                    response.Success = false;
                    response.Message = $"Insufficient stock for medicament: {medicament?.Name ?? "Unknown"}";
                    return response;
                }
            }


            foreach (var pm in prescription.PrescriptionMedicaments)
            {
                var medicament = await _medicamentRepository.GetMedicamentAsync(pm.IdMedicament);
                if (medicament != null && pm.Dose.HasValue)
                {
                    await _medicamentRepository.UpdateMedicamentStockAsync(pm.IdMedicament, pm.Dose.Value);

                    var newStock = (medicament.Stock ?? 0) - pm.Dose.Value;

                    response.UpdatedMedicaments.Add(new UpdatedMedicamentDto
                    {
                        Name = medicament.Name ?? string.Empty,
                        ReducedBy = pm.Dose.Value,
                        CurrentStock = newStock
                    });

    
                    if (newStock < 50)
                    {
                        response.Warnings.Add($"{medicament.Name} stock is getting low ");
                    }
                }
            }
        }

   
        await _prescriptionRepository.UpdatePrescriptionStatusAsync(
            request.PrescriptionId,
            request.NewStatus,
            request.CompletionDate);

  
        await _medicamentRepository.SaveChangesAsync();

        response.Success = true;
        response.Message = $"Prescription #{request.PrescriptionId} status updated to {request.NewStatus}";

        return response;
    }
}
