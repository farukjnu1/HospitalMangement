using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalMangement.ViewModels
{
    public class AppointmentVM
    {

            public int AppointmentId { get; set; }

            public TimeOnly? StartTime { get; set; }

            public TimeOnly? EndTime { get; set; }

            public int? DayId { get; set; }

            public int? DoctorId { get; set; }

            public string DayName { get; set; } = string.Empty;
            public string DoctorName { get; set; } = string.Empty;

            public List<SelectListItem> Doctor { get; set; } = new List<SelectListItem>();
            public List<SelectListItem> Days { get; set; } = new List<SelectListItem>();

            public List<string> SelectedDayIds { get; set; } = new List<string>();


        }
}

