using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalMangement.ViewModels
{
    public class DoctorVM
    {
        public string? DoctorId { get; set; } 

        public string? DoctorName { get; set; }

        public string? Addresss { get; set; }

        public DateOnly? JoiningDate { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal? VisitingFee { get; set; }

        public string? Photo { get; set; }
        public IFormFile Image { get; set; }

        public int? SpecialistId { get; set; }
        public string SpecialictName { get; set; } = string.Empty;

        public List<SelectListItem> Specialist { get; set; } = new List<SelectListItem>();
        public List<AppointmentVM> Appointments { get; set; }
    }
}
