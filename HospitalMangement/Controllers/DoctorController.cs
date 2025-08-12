using HospitalMangement.Models;
using HospitalMangement.Service;
using HospitalMangement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMangement.Controllers
{
    public class DoctorController : Controller
    {
        private readonly HospitalbContext db;
        private readonly IWebHostEnvironment en;
        private readonly ReportService reportService;

        public DoctorController(HospitalbContext db, IWebHostEnvironment en, ReportService reportService)
        {
            this.db = db;
            this.en = en;
            this.reportService = reportService;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        //public async Task<IActionResult> Create()
        //{
        //    var model = new DoctorVM
        //    {
        //        Specialist = await GetSpecialistsDropdown(),
        //        Appointments = new List<AppointmentVM>
        //        {
        //            new AppointmentVM
        //            {
        //                Days = await GetDaysDropdown(),
        //                StartTime = new TimeOnly(10, 0),
        //                EndTime = new TimeOnly(12, 30)
        //             }
        //        }
        //    };

        //    var recentDoctors = await db.Doctors
        //        .OrderByDescending(d => d.DoctorId)
        //        .Include(d => d.Specialist)
        //        .Include(d => d.Appointments)
        //        .ToListAsync();

        //    ViewBag.ShowList = true;
        //    ViewBag.RecentDoctors = recentDoctors;

        //    return View(model);
        //}



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(DoctorVM model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Checking Duplicate
        //        if (await db.Doctors.AnyAsync(d =>
        //            d.DoctorName == model.DoctorName &&
        //            d.Phone == model.PhoneNumber))
        //        {
        //            ModelState.AddModelError("", "Doctor with same name and phone already exists");
        //            model.Specialist = await GetSpecialistsDropdown();
        //            foreach (var appointment in model.Appointments)
        //                appointment.Days = await GetDaysDropdown();
        //            return View(model);
        //        }

        //        using var transaction = await db.Database.BeginTransactionAsync();

        //        try
        //        {
        //            // নতুন DoctorId তৈরি
        //            var lastDoctor = await db.Doctors.OrderByDescending(d => d.DoctorId).FirstOrDefaultAsync();
        //            var newDoctorId = "0001";
        //            if (lastDoctor != null)
        //            {
        //                var lastIdNumber = int.Parse(lastDoctor.DoctorId);
        //                newDoctorId = $"{(lastIdNumber + 1).ToString("D4")}";
        //            }

        //            var doctor = new Doctor
        //            {
        //                DoctorId = newDoctorId,
        //                DoctorName = model.DoctorName,
        //                Addres = model.Addresss,
        //                JoiningDate = model.JoiningDate,
        //                Phone = model.PhoneNumber,
        //                Email = model.Email,
        //                VisitingFee = model.VisitingFee,
        //                SpecialistId = model.SpecialistId
        //            };

        //            // ছবি আপলোড
        //            if (model.Image != null && model.Image.Length > 0)
        //            {
        //                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
        //                var filePath = Path.Combine(en.WebRootPath, "uploads/doctors", fileName);

        //                using (var stream = new FileStream(filePath, FileMode.Create))
        //                {
        //                    await model.Image.CopyToAsync(stream);
        //                }

        //                doctor.Photo = $"/uploads/doctors/{fileName}";
        //            }

        //            db.Doctors.Add(doctor);
        //            await db.SaveChangesAsync();

        //            // Appointments সেভ
        //            foreach (var appointment in model.Appointments)
        //            {
        //                if (appointment.SelectedDayIds != null)
        //                {
        //                    foreach (var dayId in appointment.SelectedDayIds)
        //                    {
        //                        if (int.TryParse(dayId, out var day))
        //                        {
        //                            var newAppointment = new Appointment
        //                            {
        //                                DoctorId = doctor.DoctorId,
        //                                DayId = day,
        //                                StartTime = appointment.StartTime,
        //                                EndTime = appointment.EndTime
        //                            };
        //                            db.Appointments.Add(newAppointment);
        //                        }
        //                    }
        //                }
        //            }

        //            await db.SaveChangesAsync();
        //            await transaction.CommitAsync();

        //            // শেষ ৫ জন ডাক্তার নিয়ে আসা
        //            var recentDoctors = await db.Doctors
        //                .OrderByDescending(d => d.DoctorId)
        //                .Take(5)
        //                .Include(d => d.Specialist)
        //                .Include(d => d.Appointments)
        //                .ToListAsync();

        //            ViewBag.ShowList = true;
        //            ViewBag.RecentDoctors = recentDoctors;

        //            // নতুন ফর্ম তৈরি
        //            model = new DoctorVM
        //            {
        //                Specialist = await GetSpecialistsDropdown(),
        //                Appointments = new List<AppointmentVM>
        //        {
        //            new AppointmentVM
        //            {
        //                Days = await GetDaysDropdown(),
        //                StartTime = new TimeOnly(10, 0),
        //                EndTime = new TimeOnly(12, 30)
        //            }
        //        }
        //            };

        //            ModelState.Clear();
        //            return View(model);
        //        }
        //        catch (Exception ex)
        //        {
        //            await transaction.RollbackAsync();
        //            ModelState.AddModelError("", $"Error: {ex.Message}");
        //        }
        //    }

        //    foreach (var state in ModelState)
        //    {
        //        foreach (var error in state.Value.Errors)
        //        {
        //            Console.WriteLine($"❌ Field: {state.Key} => Error: {error.ErrorMessage}");
        //        }
        //    }

        //    model.Specialist = await GetSpecialistsDropdown();
        //    foreach (var appointment in model.Appointments)
        //    {
        //        appointment.Days = await GetDaysDropdown();
        //    }
        //    return View(model);
        //}

        [HttpGet]
        public async Task<IActionResult> Create(string? id)
        {
            var model = new DoctorVM();

            if (!string.IsNullOrEmpty(id))
            {
                //  Edit Doctor
                var doctor = await db.Doctors
                    .Include(d => d.Appointments)
                    .FirstOrDefaultAsync(d => d.DoctorId == id);

                if (doctor == null)
                    return NotFound();

                model.DoctorId = doctor.DoctorId;
                model.DoctorName = doctor.DoctorName;
                model.Addresss = doctor.Addres;
                model.JoiningDate = doctor.JoiningDate;
                model.PhoneNumber = doctor.Phone;
                model.Email = doctor.Email;
                model.VisitingFee = doctor.VisitingFee;
                model.SpecialistId = doctor.SpecialistId;
                model.Photo = doctor.Photo;

                var daysDropdown = await GetDaysDropdown();

                model.Appointments = doctor.Appointments
                    .GroupBy(a => new { a.StartTime, a.EndTime })
                    .Select(g => new AppointmentVM
                    {
                        SelectedDayIds = g.Select(x => x.DayId.ToString()).ToList(),
                        StartTime = g.Key.StartTime,
                        EndTime = g.Key.EndTime,
                        Days = daysDropdown
                    }).ToList();
            }
            else
            {

                var lastDoctor = await db.Doctors.OrderByDescending(d => d.DoctorId).FirstOrDefaultAsync();
                var newId = "0001";
                if (lastDoctor != null)
                {
                    var lastIdNum = int.Parse(lastDoctor.DoctorId);
                    newId = (lastIdNum + 1).ToString("D4");
                }

                model.DoctorId = newId;
                model.Appointments = new List<AppointmentVM>
        {
            new AppointmentVM
            {
                Days = await GetDaysDropdown(),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(12, 30)
            }
        };
            }

            model.Specialist = await GetSpecialistsDropdown();

            var recentDoctors = await db.Doctors
                .OrderByDescending(d => d.DoctorId)
                .Include(d => d.Specialist)
                .Include(d => d.Appointments)
                .ToListAsync();

            ViewBag.ShowList = true;
            ViewBag.RecentDoctors = recentDoctors;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorVM model)
        {
            if (!string.IsNullOrEmpty(model.DoctorId))
            {
                ModelState.Remove("Image");
            }

            if (!ModelState.IsValid)
            {
                model.Specialist = await GetSpecialistsDropdown();
                foreach (var app in model.Appointments)
                    app.Days = await GetDaysDropdown();

                return View(model);
            }

            try
            {
                using var transaction = await db.Database.BeginTransactionAsync();

                var existingDoctor = await db.Doctors.FirstOrDefaultAsync(d => d.DoctorId == model.DoctorId);
                Doctor doctor;

                if (existingDoctor == null)
                {
                    // add doctor
                    doctor = new Doctor
                    {
                        DoctorId = model.DoctorId,
                        DoctorName = model.DoctorName,
                        Addres = model.Addresss,
                        JoiningDate = model.JoiningDate,
                        Phone = model.PhoneNumber,
                        Email = model.Email,
                        VisitingFee = model.VisitingFee,
                        SpecialistId = model.SpecialistId
                    };

                    db.Doctors.Add(doctor);
                }
                else
                {
                    // update doctor
                    doctor = existingDoctor;
                    doctor.DoctorName = model.DoctorName;
                    doctor.Addres = model.Addresss;
                    doctor.JoiningDate = model.JoiningDate;
                    doctor.Phone = model.PhoneNumber;
                    doctor.Email = model.Email;
                    doctor.VisitingFee = model.VisitingFee;
                    doctor.SpecialistId = model.SpecialistId;

                    db.Appointments.RemoveRange(db.Appointments.Where(a => a.DoctorId == doctor.DoctorId));
                }

                // Image save 
                if (model.Image != null && model.Image.Length > 0)
                {
                    var uploadsFolder = Path.Combine("wwwroot", "uploads", "doctor");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}_{model.Image.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    doctor.Photo = $"/uploads/doctor/{uniqueFileName}";
                }

                // Appointments
                if (model.Appointments != null)
                {
                    foreach (var appointment in model.Appointments)
                    {
                        if (appointment.SelectedDayIds != null)
                        {
                            foreach (var dayId in appointment.SelectedDayIds)
                            {
                                if (int.TryParse(dayId, out var day))
                                {
                                    db.Appointments.Add(new Appointment
                                    {
                                        DoctorId = doctor.DoctorId,
                                        DayId = day,
                                        StartTime = appointment.StartTime,
                                        EndTime = appointment.EndTime
                                    });
                                }
                            }
                        }
                    }
                }

                await db.SaveChangesAsync();
                await transaction.CommitAsync();


                ModelState.Clear();

                var newDoctorId = await GenerateNewDoctorId();

                model = new DoctorVM
                {
                    DoctorId = newDoctorId,
                    Specialist = await GetSpecialistsDropdown(),
                    Appointments = new List<AppointmentVM>
            {
                new AppointmentVM
                {
                    Days = await GetDaysDropdown(),
                    StartTime = new TimeOnly(10, 0),
                    EndTime = new TimeOnly(12, 30)
                }
            }
                };

                ViewBag.RecentDoctors = await db.Doctors
                    .OrderByDescending(d => d.DoctorId)
                    .Include(d => d.Specialist)
                    .Include(d => d.Appointments)
                    .ToListAsync();

                ViewBag.ShowList = true;

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Save Error: {ex.Message}");
                model.Specialist = await GetSpecialistsDropdown();
                foreach (var app in model.Appointments)
                    app.Days = await GetDaysDropdown();

                return View(model);
            }
        }

        private async Task<string> GenerateNewDoctorId()
        {
            var lastDoctor = await db.Doctors.OrderByDescending(d => d.DoctorId).FirstOrDefaultAsync();
            var newDoctorId = "0001";
            if (lastDoctor != null)
            {
                var lastIdNumber = int.Parse(lastDoctor.DoctorId);
                newDoctorId = (lastIdNumber + 1).ToString("D4");
            }
            return newDoctorId;
        }

        private async Task<List<SelectListItem>> GetSpecialistsDropdown()
        {
            return await db.Specialists
                .Select(s => new SelectListItem
                {
                    Value = s.SpecialistId.ToString(),
                    Text = s.SpecialistName
                }).ToListAsync();
        }

        private async Task<List<SelectListItem>> GetDaysDropdown()
        {
            return await db.AppointmentDays
                .Select(d => new SelectListItem
                {
                    Value = d.DayId.ToString(),
                    Text = d.DayNames
                }).ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var doctor = await db.Doctors.FindAsync(id);

            var appointments = db.Appointments.Where(a => a.DoctorId == id);
            db.Appointments.RemoveRange(appointments);

            if (!string.IsNullOrEmpty(doctor.Photo))
            {
                var photoPath = Path.Combine(en.WebRootPath, doctor.Photo.TrimStart('/'));
                if (System.IO.File.Exists(photoPath))
                {
                    System.IO.File.Delete(photoPath);
                }
            }

            db.Doctors.Remove(doctor);
            await db.SaveChangesAsync();

            return Ok();
        }



        public async Task<IActionResult> Report()
        {
            var doctors = await db.Doctors
                .Include(d => d.Specialist)
                .OrderByDescending(d => d.JoiningDate)
                .ToListAsync();

            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> ExportReport(string format)
        {
            var doctors = await db.Doctors
                .Include(d => d.Specialist)
                .ToListAsync();

            byte[] fileBytes;
            string contentType, fileName;

            switch (format.ToLower())
            {
                case "excel":
                    fileBytes = reportService.GenerateExcelReport(doctors);
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd}.xlsx";
                    break;
                case "pdf":
                    fileBytes = reportService.GeneratePdfReport(doctors);
                    contentType = "application/pdf";
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd}.pdf";
                    break;
                case "word":
                    fileBytes = reportService.GenerateWordReport(doctors);
                    contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    fileName = $"Doctors_Report_{DateTime.Now:yyyyMMdd}.docx";
                    break;
                default:
                    return BadRequest("Invalid format");
            }

            return File(fileBytes, contentType, fileName);
        }
    }
}








