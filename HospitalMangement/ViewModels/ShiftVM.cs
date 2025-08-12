using HospitalMangement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalMangement.ViewModels
{
    public class ShiftVM
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int SelectedShiftCode { get; set; }

        public List<SelectListItem> Shifts { get; set; } = new();
        public List<decimal> SelectedEmployeeIds { get; set; } = new List<decimal>();

        public List<HrmEmployee> FilteredEmployees { get; set; } = new();
        public List<HrmAtdRosterScheduleEntry> AssignedRosterList { get; set; } = new();
        public List<RosterEntryVM> RosterEntries { get; set; } = new List<RosterEntryVM>();
    }
}
