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
    public class PatientController : Controller
    {
        private readonly MedicalOfficeDbContext _context;

        public PatientController(MedicalOfficeDbContext context)
        {
            _context = context;
        }

        // GET: Patient
        public async Task<IActionResult> Index()
        {
            var patients = _context.Patients
                .Include(p => p.Doctor)
                .Include(p => p.MedicalTrial)
                .Include(p => p.PatientConditions).ThenInclude(pc => pc.Condition)
                .AsNoTracking();
            //var patients = from p in _context.Patients
            //               join d in _context.Doctors on p.DoctorId equals d.Id
            //               select new Patient
            //               {
            //                   Id = p.Id,
            //                   Insurance = p.Insurance,
            //                   FirstName = p.FirstName,
            //                   MiddleName = p.MiddleName,
            //                   LastName = p.LastName,
            //                   //DoB = p.DoB,
            //                   ExpVisitsYr = p.ExpVisitsYr,
            //                   //PhoneFormtted = p.PhoneFormtted,
            //                   EMail = p.EMail,
            //                   DoctorId = p.DoctorId,
            //                   Doctor = d
            //               };
            return View(await patients.ToListAsync());
        }

        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.Doctor)
				.Include(p => p.MedicalTrial)
                .Include(p => p.PatientConditions).ThenInclude(pc => pc.Condition)
				.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patient/Create
        public IActionResult Create()
        {
            Patient patient = new Patient();
            PopulateCheckedConditionData(patient);  // create the checkboxes for contions
            PopulateDropDownLists();  //ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FirstName");
			return View(patient);
        }

        // POST: Patient/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Insurance,FirstName,MiddleName,LastName,DoB," + 
            "ExpVisitsYr,Phone,EMail,Coverage,MedicalTrialId,DoctorId")] Patient patient, string[] selectedOptions)
        {
            try
            {
                // Add selected conditions
                if (selectedOptions != null) 
                {
					foreach (var condition in selectedOptions)
					{
                        var conditionToAdd = new PatientCondition { PatientId = patient.Id, ConditionId = int.Parse(condition) };
                        patient.PatientConditions.Add(conditionToAdd);
					}
				}

				if (ModelState.IsValid)
				{
					_context.Add(patient);
					await _context.SaveChangesAsync();
					return RedirectToAction(nameof(Index));
				}
			}
            catch (RetryLimitExceededException /* dex */) // This is a transaction in thedatabase
            {
                ModelState.AddModelError("", "Unable to save changes after multiple atempts. " +
                    "Try again, if the problem persists, see your administrator.");
            }
			catch (DbUpdateException dex)
            {
				string dbMessage = dex.GetBaseException().Message;
				if (dbMessage.Contains("UNIQUE") && dbMessage.Contains("Patients.Insurance"))
				{
					ModelState.AddModelError("Insurance", "Unable to save changes. Remember, no duplicate Insurance numbers.");
				}
				else if (dbMessage.Contains("UNIQUE") && dbMessage.Contains("Patients.DoB"))
				{
                    ModelState.AddModelError("", "Unable to save changes. No duplicate names and DoB.");
				}
				else
				{
					ModelState.AddModelError("", "Unable to save changes. Try again, if problem persists see your system administrator.");
				}
			}
            PopulateCheckedConditionData(patient);
            //ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FirstName", patient.DoctorId);
			PopulateDropDownLists(patient);
            return View(patient);
        }

        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.PatientConditions).ThenInclude(pc => pc.Condition)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
            {
                return NotFound();
            }
            PopulateCheckedConditionData(patient);
            //ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FirstName", patient.DoctorId);
            PopulateDropDownLists(patient);
            return View(patient);
        }

        // POST: Patient/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string[] selectedOptions)
        {
            // Go get the patient to update
            var patientToUpdate = await _context.Patients
                .Include( p => p.PatientConditions).ThenInclude(c => c.Condition)
                .FirstOrDefaultAsync(p => p.Id == id);

            // Check if patient found or exit
            if (patientToUpdate == null)
            {
                return NotFound();
            }

            // Update patient condition
            UpdatePatientConditions(patientToUpdate, selectedOptions );

            //Try to update patient with the values posted
            if (await TryUpdateModelAsync<Patient>(patientToUpdate, "",
                p => p.Insurance, p => p.FirstName, p => p.MiddleName, p => p.LastName, p => p.DoB,
                p => p.ExpVisitsYr, p => p.Phone, p => p.EMail, p => p.Coverage, p => p.MedicalTrialId, p => p.DoctorId))
            {
                try
                {
                    await _context.SaveChangesAsync();
					return RedirectToAction(nameof(Index));
				}
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patientToUpdate.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
				catch (DbUpdateException dex)
				{
                    string dbMessage = dex.GetBaseException().Message;
					if (dbMessage.Contains("UNIQUE") && dbMessage.Contains("Patients.Insurance"))
					{
						ModelState.AddModelError("Insurance", "Unable to save changes. Remember, no duplicate Insurance numbers.");
					}
                    else if (dbMessage.Contains("UNIQUE") && dbMessage.Contains("Patients.DoB"))
                    {
                        ModelState.AddModelError("", "Unable to save changes. No duplicate names and DoB.");
                    }
					else
					{
						ModelState.AddModelError("", "Unable to save changes. Try again, if problem persists see your system administrator.");
					}
				}
			}
			//ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FirstName", patient.DoctorId);
			PopulateDropDownLists(patientToUpdate);
            return View(patientToUpdate);
        }

        //old from above
		//public async Task<IActionResult> Edit(int id, [Bind("Id,Insurance,FirstName,MiddleName,LastName,DoB,ExpVisitsYr,Phone,EMail,Coverage,DoctorId")] Patient patient)
		//{
		//	if (id != patient.Id)
		//	{
		//		return NotFound();
		//	}

		//	if (ModelState.IsValid)
		//	{
		//		try
		//		{
		//			_context.Update(patient);
		//			await _context.SaveChangesAsync();
		//		}
		//		catch (DbUpdateConcurrencyException)
		//		{
		//			if (!PatientExists(patient.Id))
		//			{
		//				return NotFound();
		//			}
		//			else
		//			{
		//				throw;
		//			}
		//		}
		//		return RedirectToAction(nameof(Index));
		//	}
		//	//ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FirstName", patient.DoctorId);
		//	PopulateDropDownLists(patient);
		//	return View(patient);
		//}

		// GET: Patient/Delete/5
		public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.Doctor)
				.Include(p => p.MedicalTrial)
				.Include(p => p.PatientConditions).ThenInclude(pc => pc.Condition)
				.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
			var patient = await _context.Patients
            	.Include(p => p.Doctor)
				.Include(p => p.MedicalTrial)
				.Include(p => p.PatientConditions).ThenInclude(pc => pc.Condition)
				.FirstOrDefaultAsync(m => m.Id == id);

            try
            {
				if (patient != null)
				{
					_context.Patients.Remove(patient);
				}
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			catch (DbUpdateException)
            {
                //really no reason a delete should fail, only if db connection is lost
                ModelState.AddModelError("", "Unable to delete record. If problem persists, see your administrator.");
            }
            return View(patient);
        }


        // Create methods that return each SelectList seperately
        //and one methed to load into ViewData
        //This allows for AJAX requests to refresh DDL data later
        private SelectList DoctorSelectList(int? selectedId)
        {
            return new SelectList(_context.Doctors
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName),"Id","FormalName",selectedId);
        }
        private SelectList TrialSelectList(int? selectedId)
        {
            return new SelectList(_context.MedicalTrials
                .OrderBy(t => t.TrialName),"Id","TrialName",selectedId);
        }
        private void PopulateDropDownLists(Patient? patient = null)
        {
            //var dQuery = from d in _context.Doctors
            //             orderby d.LastName, d.FirstName
            //             select d;
            ViewData["DoctorId"] = DoctorSelectList(patient?.DoctorId);
            ViewData["MedicalTrialId"] = TrialSelectList(patient?.MedicalTrialId);
        }

        // Prepare a collection of checkbox ViewModel objects, one for each condition
        // Set Checked equal to True for those already in the Patient's medical history
        private void PopulateCheckedConditionData(Patient patient)
        {
            // For this to work, you must have Included the PatientConditions
            //in the Patient
            var allOptions = _context.Conditions;
            var currentOptionIds = new HashSet<int>(patient.PatientConditions.Select(p => p.ConditionId));
            var checkBoxes = new List<CheckOptionVM>();

            foreach (var option in allOptions)
            {
                checkBoxes.Add(new CheckOptionVM
                {
                    Id = option.Id,
                    DisplayText = option.ConditionName,
                    Checked = currentOptionIds.Contains(option.Id)
                });
            }
            ViewData["ConditionOptions"] = checkBoxes;
        }

		// Update patient's conditions in PatientCondition to the selected conditions
		private void UpdatePatientConditions(Patient patientToUpdate, string[] selectedOptions)
        {
            if(selectedOptions == null)
            {
                // replace old conditions with an empty array
                patientToUpdate.PatientConditions = new List<PatientCondition>();
                return;
            }

            var selectedOptionsHS = new HashSet<string>(selectedOptions);
            var patientOptionsHS = new HashSet<int>
                (patientToUpdate.PatientConditions.Select(c => c.ConditionId)); //Ids of the currently selected conditions

			foreach (var option in _context.Conditions)
			{
                if (selectedOptionsHS.Contains(option.Id.ToString()))  // checkbox is checked
                {
                    if (!patientOptionsHS.Contains(option.Id))    // but not in history
                    {
                        patientToUpdate.PatientConditions.Add(new PatientCondition { PatientId = patientToUpdate.Id, ConditionId = option.Id });
                    }
                }
                else
                {
                    // Checkbox not checked
                    if(patientOptionsHS.Contains(option.Id))  // Id is in history, so remove
                    {
                        PatientCondition patientConditionToRemove = patientToUpdate
                            .PatientConditions.SingleOrDefault(c => c.ConditionId == option.Id);
                        _context.Remove(patientConditionToRemove);
                    }
                }
			}
		}

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }
    }
}
