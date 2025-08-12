using System;
using System.Collections.Generic;

namespace HospitalMangement.Models;

public partial class AppointmentDay
{
    public int DayId { get; set; }

    public string? DayNames { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
