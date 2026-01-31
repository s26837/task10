using Microsoft.AspNetCore.Mvc;
using task10.Services;

namespace task10.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }


    [HttpGet("{id}/prescriptions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatientPrescriptionSummary(int id)
    {
        try
        {
            var result = await _patientService.GetPatientPrescriptionSummaryAsync(id);

            if (result == null)
            {
                return NotFound(new { message = $"Patient with ID {id} not found" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving prescription summary for patient {PatientId}", id);
            throw;
        }
    }
}
