namespace task10.DTOs;

public class UpdatePrescriptionStatusResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<UpdatedMedicamentDto> UpdatedMedicaments { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

public class UpdatedMedicamentDto
{
    public string Name { get; set; } = string.Empty;
    public int ReducedBy { get; set; }
    public int CurrentStock { get; set; }
}
