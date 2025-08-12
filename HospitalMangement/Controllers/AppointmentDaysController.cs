using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HospitalMangement.Models;

namespace HospitalMangement.Controllers
{
    public class AppointmentDaysController : Controller
    {
        private readonly HospitalbContext _context;

        public AppointmentDaysController(HospitalbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.AppointmentDays.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointmentDay = await _context.AppointmentDays
                .FirstOrDefaultAsync(m => m.DayId == id);
            if (appointmentDay == null)
            {
                return NotFound();
            }

            return View(appointmentDay);
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DayId,DayNames")] AppointmentDay appointmentDay)
        {
            if (ModelState.IsValid)
            {
                _context.Add(appointmentDay);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(appointmentDay);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointmentDay = await _context.AppointmentDays.FindAsync(id);
            if (appointmentDay == null)
            {
                return NotFound();
            }
            return View(appointmentDay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DayId,DayNames")] AppointmentDay appointmentDay)
        {
            if (id != appointmentDay.DayId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(appointmentDay);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentDayExists(appointmentDay.DayId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(appointmentDay);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointmentDay = await _context.AppointmentDays
                .FirstOrDefaultAsync(m => m.DayId == id);
            if (appointmentDay == null)
            {
                return NotFound();
            }

            return View(appointmentDay);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointmentDay = await _context.AppointmentDays.FindAsync(id);
            if (appointmentDay != null)
            {
                _context.AppointmentDays.Remove(appointmentDay);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AppointmentDayExists(int id)
        {
            return _context.AppointmentDays.Any(e => e.DayId == id);
        }
    }
}
