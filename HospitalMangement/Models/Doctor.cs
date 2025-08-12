using System;
using System.Collections.Generic;

namespace HospitalMangement.Models;

public partial class Doctor
{
    public string DoctorId { get; set; } = null!;

    public string? DoctorName { get; set; }

    public string? Addres { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public int? SpecialistId { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public decimal? VisitingFee { get; set; }

    public string? Photo { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Specialist? Specialist { get; set; }
}
