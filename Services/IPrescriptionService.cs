using task10.DTOs;

namespace task10.Services;

public interface IPrescriptionService
{
    Task<UpdatePrescriptionStatusResponse> UpdatePrescriptionStatusAsync(UpdatePrescriptionStatusRequest request);
}
