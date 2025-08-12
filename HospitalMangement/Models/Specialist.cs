using System;
using System.Collections.Generic;

namespace HospitalMangement.Models;

public partial class Specialist
{
    public int SpecialistId { get; set; }

    public string? SpecialistName { get; set; }

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
