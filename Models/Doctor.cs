using System;
using System.Collections.Generic;

namespace task10.Models;

public partial class Doctor
{
    public int IdDoctor { get; set; }

    public string? Name { get; set; }

    public string? Specialization { get; set; }

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
