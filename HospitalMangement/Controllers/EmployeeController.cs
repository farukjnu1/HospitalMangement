using System.Linq;
using HospitalMangement.Models;
using HospitalMangement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMangement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly HospitalbContext db;

        public EmployeeController(HospitalbContext db)
        {
            this.db = db;
        }

        public IActionResult Index()
        {
            var vm = new ShiftVM
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today,
                Shifts = db.HrmAtdShifts.Select(s =>
                    new SelectListItem
                    {
                        Value = s.ShiftCode.ToString(),
                        Text = s.ShiftName
                    }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Filter(ShiftVM vm)
        {
            vm.Shifts = db.HrmAtdShifts
                .Select(s => new SelectListItem
                {
                    Value = s.ShiftCode.ToString(),
                    Text = s.ShiftName
                }).ToList();

            vm.FilteredEmployees = db.HrmEmployees.ToList();

            vm.AssignedRosterList = new List<HrmAtdRosterScheduleEntry>();

            return View("Index", vm);
        }


        [HttpPost]
        public IActionResult Assign(ShiftVM vm)
        {
            if (vm == null || vm.SelectedEmployeeIds == null || vm.SelectedEmployeeIds.Count == 0 || vm.SelectedShiftCode == 0)
            {
                TempData["Error"] = "Please select employees and a shift before assigning.";
                return RedirectToAction("Index");
            }

            var dateRange = Enumerable.Range(0, (vm.ToDate - vm.FromDate).Days + 1)
                                      .Select(offset => vm.FromDate.AddDays(offset));

            foreach (var empId in vm.SelectedEmployeeIds)
            {
                //  Get Employee record
                var employee = db.HrmEmployees.FirstOrDefault(e => e.AiId == (int)empId);
                if (employee == null)
                    continue;

                foreach (var date in dateRange)
                {
                    var alreadyExists = db.HrmAtdRosterScheduleEntries
                        .Any(x => x.AiId == empId && x.Date.Date == date.Date);

                    if (!alreadyExists)
                    {
                        var entry = new HrmAtdRosterScheduleEntry
                        {
                            RosterScheduleCode = "RS-" + Guid.NewGuid().ToString("N").Substring(0, 8),
                            EmployeeId = employee.EmployeeId, 
                            Date = date,
                            ShiftCode = vm.SelectedShiftCode,
                            Remarks = "Auto Assigned",
                            EntryDate = DateTime.Now
                        };

                        db.HrmAtdRosterScheduleEntries.Add(entry);
                    }
                }
            }

            try
            {
                int rows = db.SaveChanges(); 
                Console.WriteLine("Inserted rows: " + rows);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Save failed: " + ex.Message;
                return View("Index", vm);
            }

             //Reload assigned entries to show
            vm.AssignedRosterList = db.HrmAtdRosterScheduleEntries
      .Where(x => vm.SelectedEmployeeIds.Contains((int)x.AiId)
                  && x.Date.Date >= vm.FromDate.Date && x.Date.Date <= vm.ToDate.Date)
      .ToList();


            vm.Shifts = db.HrmAtdShifts
                .Select(s => new SelectListItem
                {
                    Value = s.ShiftCode.ToString(),
                    Text = s.ShiftName
                }).ToList();

            vm.FilteredEmployees = db.HrmEmployees
       .Where(e => vm.SelectedEmployeeIds.Contains(e.AiId))  
       .ToList();


            TempData["Success"] = "Shift assigned successfully!";
            return View("Index", vm);
        }
    }
}
