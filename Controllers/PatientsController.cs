using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LunaiWellnessApp.Data;
using LunaiWellnessApp.Models;

namespace LunaiWellnessApp.Controllers
{
    public class PatientsController : Controller
    {
        private readonly LunaiContext _context;

        // # Controller constructor with dependency injection of the data context
        public PatientsController(LunaiContext context)
        {
            _context = context;
        }

        // # GET: Patients (list all patient records)
        public async Task<IActionResult> Index()
        {
            // # Fetch all patients from the database asynchronously
            var patientsList = await _context.Patients.ToListAsync();
            return View(patientsList);
        }

        // # GET: Patients/Details/5 (show details for a specific patient)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                // # If no id was provided in the URL, return 404 Not Found
                return NotFound();
            }

            // # Find the patient in the database by ID
            var patient = await _context.Patients.FirstOrDefaultAsync(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();  // No patient with that ID
            }

            return View(patient);  // Pass the patient to the Details view
        }

        // # GET: Patients/Create (show the form to create a new patient)
        public IActionResult Create()
        {
            return View();
        }

        // # POST: Patients/Create (process the form submission to add a new patient)
        [HttpPost]
        [ValidateAntiForgeryToken]  // Protect against CSRF
        public async Task<IActionResult> Create([Bind("Name,DOB,Gender,AppointmentDate,Diagnosis")] Patient patient)
        {
            // # ModelState validation: ensure submitted data meets our model rules
            if (ModelState.IsValid)
            {
                _context.Add(patient);        // Prepare to add new patient
                await _context.SaveChangesAsync();  // Save to database
                return RedirectToAction(nameof(Index));  // Go back to list
            }
            // # If we got here, something was invalid – redisplay form with errors
            return View(patient);
        }

        // # GET: Patients/Edit/5 (show form to edit an existing patient)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // # POST: Patients/Edit/5 (handle form submission to update a patient)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientId,Name,DOB,Gender,AppointmentDate,Diagnosis")] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);          // Mark patient as updated
                    await _context.SaveChangesAsync(); // Save changes
                }
                catch (DbUpdateConcurrencyException)
                {
                    // # If update failed, check if patient still exists in DB
                    if (!_context.Patients.Any(e => e.PatientId == patient.PatientId))
                        return NotFound();
                    else
                        throw;  // Unexpected concurrency issue, rethrow
                }
                return RedirectToAction(nameof(Index));
            }
            // # If validation failed, return to the form with current data
            return View(patient);
        }

        // # GET: Patients/Delete/5 (show a confirmation page for deletion)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // # POST: Patients/Delete/5 (confirmed deletion of a patient record)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
