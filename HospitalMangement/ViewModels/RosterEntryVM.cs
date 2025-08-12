namespace HospitalMangement.ViewModels
{
    public class RosterEntryVM
    {
        public decimal AiId { get; set; }

        public string RosterScheduleCode { get; set; } = null!;

        public string EmployeeId { get; set; } = null!;

        public DateTime Date { get; set; }

        public int ShiftCode { get; set; }

        public string Remarks { get; set; } = null!;

        public DateTime? EntryDate { get; set; }

        public DateTime? ModifyDate { get; set; }
        public string EmployeeName { get; set; } = null!;

        public string DesignationCode { get; set; } = null!;
        public string? DesignationName { get; set; }
        public string SelectedEmployeeId { get; set; } = null!;
        
    }
}
