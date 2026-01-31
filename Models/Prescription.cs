using System;
using System.Collections.Generic;

namespace task10.Models;

public partial class Prescription
{
    public int IdPrescription { get; set; }

    public DateTime? Date { get; set; }

    public DateTime? DueDate { get; set; }

    public int? IdPatient { get; set; }

    public int? IdDoctor { get; set; }

    public string? Status { get; set; }

    public virtual Doctor? IdDoctorNavigation { get; set; }

    public virtual Patient? IdPatientNavigation { get; set; }

    public virtual ICollection<PrescriptionMedicament> PrescriptionMedicaments { get; set; } = new List<PrescriptionMedicament>();
}
