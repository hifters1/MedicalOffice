using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MedicalOffice.Data;
using MedicalOffice.Models;
using MedicalOffice.ViewModels;
using Microsoft.EntityFrameworkCore.Storage;

namespace MedicalOffice.Controllers
{
    public class DoctorController : Controller
    {
        private readonly MedicalOfficeDbContext _context;

        public DoctorController(MedicalOfficeDbContext context)
        {
            _context = context;
        }

        // GET: Doctor
        public async Task<IActionResult> Index()
        {
            return View(await _context.Doctors
				.Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
				.AsNoTracking().ToListAsync());
        }

        // GET: Doctor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.Patients)
                .Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctor/Create
        public IActionResult Create()
        {
            Doctor doctor = new Doctor();
            PopulateAssignedSpecialtyData(doctor);
            return View(doctor);
        }

        // POST: Doctor/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,MiddleName,LastName")] Doctor doctor, string[] selectedOptions)
        {
            try
            {
                UpdateDoctorSpecialties(selectedOptions, doctor);
				if (ModelState.IsValid)
				{
					_context.Add(doctor);
					await _context.SaveChangesAsync();
					return RedirectToAction(nameof(Index));
				}
			}
            catch(RetryLimitExceededException)  // Now doctor is a complex object
            {
                ModelState.AddModelError("", "Unable to save changes after multiple attempts. Try again, or contact system administrator.");
            }
			catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. If persists, contact system administrator.");
            }
            // Redisplay the selected options
            PopulateAssignedSpecialtyData(doctor);
            return View(doctor);
        }

        // GET: Doctor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            PopulateAssignedSpecialtyData(doctor);
            return View(doctor);
        }

        // POST: Doctor/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string[] selectedOptions)
        {
            // Get Doctor to update
            var doctorToUpdate = await _context.Doctors
                .Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.Id == id);
            
            // check for doctor
            if (doctorToUpdate == null)
            {
                return NotFound();
            }

            //  Need to update doctor prior to validating
            UpdateDoctorSpecialties(selectedOptions, doctorToUpdate);

            //try updating with info posted
            if (await TryUpdateModelAsync<Doctor>(doctorToUpdate, "",
                d => d.FirstName, d => d.MiddleName, d => d.LastName))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    //return RedirectToAction(nameof(Index));

                    // Instead retrun back to the details
                    return RedirectToAction("Details", new { doctorToUpdate.Id });
                }
                catch(RetryLimitExceededException)
                {
                    ModelState.AddModelError("", "Unable to save data after several retries. It persists, contact administrator.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctorToUpdate.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Unable to save change. If persists, contact administrator.");
                }
            }
            // database update failed, reload the view with selected items
            PopulateAssignedSpecialtyData(doctorToUpdate);
            return View(doctorToUpdate);
        }

        // GET: Doctor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
				.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors
				.Include(d => d.DoctorSpecialties).ThenInclude(d => d.Specialty)
                .FirstOrDefaultAsync(m => m.Id == id);

			try
            {
				if (doctor != null)
				{
					_context.Doctors.Remove(doctor);
				}

				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			catch (DbUpdateException dex)
            {
                if(dex.GetBaseException().Message.Contains("FORIEGN KEY constraint failed"))
                {
                    ModelState.AddModelError("", "Unable to delete doctor. Doctor still has patients.");
                }
                else
                {
                    ModelState.AddModelError("", "Unable to save. If persists, contact administrator.");
                }
            }
            return View(doctor);
        }

        private void PopulateAssignedSpecialtyData(Doctor doctor)
        {
            // For this to work, you must include the child collection in the parent object
            var allOptions = _context.Specialties;
            var currentOptionsHS = new HashSet<int>(doctor.DoctorSpecialties.Select(d => d.SpecialtyId));

            // Instead of one list with boolean, we will make two lists
            var selected = new List<ListOptionVM>();
            var availaable = new List<ListOptionVM>();
            foreach (var option in allOptions)
            {
                if (currentOptionsHS.Contains(option.Id))
                {
                    selected.Add(new ListOptionVM
                    {
                        Id = option.Id,
                        DisplayText = option.SpecialtyName
                    });
                }
                else
                {
                    availaable.Add(new ListOptionVM
                    {
                        Id = option.Id,
                        DisplayText = option.SpecialtyName
                    });
                }
            }
            ViewData["selOpts"] = new MultiSelectList(selected.OrderBy(d => d.DisplayText),"Id","DisplayText");
            ViewData["availOpts"] = new MultiSelectList(availaable.OrderBy(d => d.DisplayText), "Id", "DisplayText");
        }

        private void UpdateDoctorSpecialties(string[] selectedOptions, Doctor doctorToUpdate)
        {
            if(selectedOptions == null)
            {
                doctorToUpdate.DoctorSpecialties = new List<DoctorSpecialty>();
                return;
            }

            var selectedOptionsHS = new HashSet<string>(selectedOptions);
            var currentOptionsHS = new HashSet<int>(doctorToUpdate.DoctorSpecialties.Select(b => b.SpecialtyId));
			foreach (var s in _context.Specialties)
			{
				if(selectedOptionsHS.Contains(s.Id.ToString()))   // it is selected
                {
                    if(!currentOptionsHS.Contains(s.Id))   // but not in the current selection
                    {
                        doctorToUpdate.DoctorSpecialties.Add(new DoctorSpecialty
                        {
                            SpecialtyId = s.Id,
                            DoctorId = doctorToUpdate.Id
                        });
                    }
                }
                else   // not selected
                {
                    if(currentOptionsHS.Contains(s.Id))  // specialty has been unselected
                    {
                        DoctorSpecialty? specToRemove = doctorToUpdate.DoctorSpecialties.
                            FirstOrDefault(d => d.SpecialtyId == s.Id);  
                        if (specToRemove != null)
                        {
                            _context.Remove(specToRemove);
                        }
                    }
                }
			}
		}

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.Id == id);
        }
    }
}
