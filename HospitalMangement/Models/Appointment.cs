using System;
using System.Collections.Generic;

namespace HospitalMangement.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public string? DoctorId { get; set; }

    public int? DayId { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public virtual AppointmentDay? Day { get; set; }

    public virtual Doctor? Doctor { get; set; }
}
