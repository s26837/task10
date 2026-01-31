using System.ComponentModel.DataAnnotations;

namespace task10.DTOs;

public class UpdatePrescriptionStatusRequest
{
    [Required]
    public int PrescriptionId { get; set; }

    [Required]
    [RegularExpression("^(Completed|Canceled)$", ErrorMessage = "Status must be either 'Completed' or 'Canceled'")]
    public string NewStatus { get; set; } = string.Empty;

    public DateTime? CompletionDate { get; set; }
}
