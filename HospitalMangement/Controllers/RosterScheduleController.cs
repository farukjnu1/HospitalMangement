using System.Linq;
using HospitalMangement.Models;
using HospitalMangement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace HospitalMangement.Controllers
{
    public class RosterScheduleController : Controller
    {
        private readonly HospitalbContext db;

        public RosterScheduleController(HospitalbContext db)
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
            var listRosterSchedule = new List<RosterEntryVM>();
            var listEmployee = db.HrmEmployees.ToList();
            var listDesignation = db.HrmDefDesignations.ToList();
            var listRosterScheduleEntries = db.HrmAtdRosterScheduleEntries.ToList();
            foreach (var item in listEmployee)
            {
                var oRosterScheduleEntry = listRosterScheduleEntries.Where(x => x.EmployeeId == item.EmployeeId).FirstOrDefault();
                if (oRosterScheduleEntry == null)
                {
                    var oRosterSchedule = new RosterEntryVM();
                    oRosterSchedule.ShiftCode = 0;
                    oRosterSchedule.EmployeeId = item.EmployeeId;
                    oRosterSchedule.DesignationCode = item.DesignationCode;
                    oRosterSchedule.EmployeeName = item.Name;
                    var oDesignation = (from x in listDesignation where x.DesignationCode == oRosterSchedule.DesignationCode select x).FirstOrDefault();
                    oRosterSchedule.DesignationName = oDesignation == null ? string.Empty : oDesignation.DesignationName;

                    listRosterSchedule.Add(oRosterSchedule);
                }
                else
                {
                    var oRosterSchedule = new RosterEntryVM();
                    oRosterSchedule.AiId = oRosterScheduleEntry.AiId;
                    oRosterSchedule.ShiftCode = oRosterScheduleEntry.ShiftCode;
                    oRosterSchedule.Remarks = oRosterScheduleEntry.Remarks;
                    oRosterSchedule.RosterScheduleCode = oRosterScheduleEntry.RosterScheduleCode;
                    oRosterSchedule.Date = oRosterScheduleEntry.Date;
                    oRosterSchedule.EntryDate = oRosterScheduleEntry.EntryDate;
                    oRosterSchedule.ModifyDate = oRosterScheduleEntry.ModifyDate;
                    oRosterSchedule.EmployeeId = oRosterScheduleEntry.EmployeeId;
                    oRosterSchedule.DesignationCode = item.DesignationCode;
                    oRosterSchedule.EmployeeName = item.Name;
                    var oDesignation = (from x in listDesignation where x.DesignationCode == oRosterSchedule.DesignationCode select x).FirstOrDefault();
                    oRosterSchedule.DesignationName = oDesignation == null ? string.Empty : oDesignation.DesignationName;

                    listRosterSchedule.Add(oRosterSchedule);
                }
            }
            vm.RosterEntries = listRosterSchedule;
            return View(vm);
        }

        public IActionResult Create(ShiftVM shift, string[] SelectedEmployeeIds)
        {

            foreach (var SelectedEmployeeId in SelectedEmployeeIds)
            {
                for (DateTime date = shift.FromDate; date <= shift.ToDate; date = date.AddDays(1))
                {
                    var oRosterScheduleEntry = db.HrmAtdRosterScheduleEntries.Where(x => x.EmployeeId == SelectedEmployeeId && x.Date.Date == date.Date).FirstOrDefault();
                    if (oRosterScheduleEntry == null)
                    {
                        oRosterScheduleEntry = new HrmAtdRosterScheduleEntry();
                        oRosterScheduleEntry.EmployeeId = SelectedEmployeeId;
                        oRosterScheduleEntry.Date = date;
                        oRosterScheduleEntry.EntryDate = DateTime.Now;
                        oRosterScheduleEntry.Remarks = "inserted";
                        oRosterScheduleEntry.RosterScheduleCode = "RS-" + Guid.NewGuid().ToString("N").Substring(0, 8);
                        oRosterScheduleEntry.ShiftCode = shift.SelectedShiftCode;
                        db.HrmAtdRosterScheduleEntries.Add(oRosterScheduleEntry);
                        db.SaveChanges();
                    }
                    else
                    {
                        oRosterScheduleEntry.EmployeeId = SelectedEmployeeId;
                        oRosterScheduleEntry.Date = date;
                        oRosterScheduleEntry.ModifyDate = DateTime.Now;
                        oRosterScheduleEntry.Remarks = "updated";
                        oRosterScheduleEntry.RosterScheduleCode = "RS-" + Guid.NewGuid().ToString("N").Substring(0, 8);
                        oRosterScheduleEntry.ShiftCode = shift.SelectedShiftCode;
                        db.SaveChanges();
                    }
                }
            }
            return RedirectToAction("Index");
        }

    }
}
