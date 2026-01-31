namespace task10.DTOs;

public class PatientPrescriptionSummaryDto
{
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? InsuranceProvider { get; set; }
    public List<PrescriptionSummaryDto> ActivePrescriptions { get; set; } = new();
}

public class PrescriptionSummaryDto
{
    public int PrescriptionId { get; set; }
    public string IssuedDate { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
    public int DaysRemaining { get; set; }
    public DoctorDto Doctor { get; set; } = null!;
    public List<MedicationDto> Medications { get; set; } = new();
}

public class DoctorDto
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
}

public class MedicationDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
}
