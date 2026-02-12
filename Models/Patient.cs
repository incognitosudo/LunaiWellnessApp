using System;
using System.ComponentModel.DataAnnotations;
// # The Patient model represents a patient record in the system
namespace LunaiWellnessApp.Models
{
    public class Patient
    {
        // # Primary key for the patient record
        public int PatientId { get; set; }

        // # Patient's full name (required, max length 100)
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        // # Patient's date of birth (optional in this example)
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DOB { get; set; }

        // # Patient's gender (required)
        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        // # Scheduled appointment date (required)
        [Required(ErrorMessage = "Appointment Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        // # Diagnosis or notes from the appointment (required, max length 250)
        [Required(ErrorMessage = "Diagnosis is required")]
        [StringLength(250, ErrorMessage = "Diagnosis cannot exceed 250 characters")]yt
        public string Diagnosis { get; set; }
    }
}
