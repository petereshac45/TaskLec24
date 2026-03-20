using Microsoft.AspNetCore.Mvc;
using TaskLec24.Models;

namespace Task24.Controllers
{
    public class DoctorController : Controller
    {
        static List<Doctor> doctors = new List<Doctor>()
        {
            new Doctor { Name="Dr Ahmed", Specialization="Cardiology", Image="/images/doctor1.jpg"},
            new Doctor { Name="Dr Ali", Specialization="Pediatrics", Image="/images/doctor2.jpg"},
            new Doctor { Name="Dr Omar", Specialization="Surgery", Image="/images/doctor3.jpg"},
            new Doctor { Name="Dr Tomas", Specialization="Dermatology", Image="/images/doctor4.jpg"}
        };

        static List<Reservation> reservations = new List<Reservation>();

        
        public IActionResult BookAppointment(string name, string specialization)
        {
            var result = doctors.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                result = result.Where(d => d.Name.ToLower().Contains(name.ToLower()));

            if (!string.IsNullOrEmpty(specialization))
                result = result.Where(d => d.Specialization.ToLower().Contains(specialization.ToLower()));

            return View(result.ToList());
        }

        
        public IActionResult CompleteAppointment(string doctorName)
        {
            ViewBag.DoctorName = doctorName;
            var slots = GenerateAvailableSlots(doctorName);

            return View(slots);
        }

        
        [HttpPost]
        public IActionResult CompleteAppointment(string patientName, string doctorName, DateTime selectedDateTime)
        {
            reservations.Add(new Reservation
            {
                PatientName = patientName,
                DoctorName = doctorName,
                DateTime = selectedDateTime
            });

            ViewBag.Message = "Reservation Completed Successfully ✅";

            return View("ReservationsManagement", reservations);
        }

        
        public IActionResult ReservationsManagement()
        {
            return View(reservations);
        }

        
        private List<DateTime> GenerateAvailableSlots(string doctorName)
        {
            var slots = new List<DateTime>();
            DateTime start = DateTime.Today;

            for (int i = 0; i < 7; i++)
            {
                var day = start.AddDays(i);


                if (day.DayOfWeek == DayOfWeek.Friday || day.DayOfWeek == DayOfWeek.Saturday)
                    continue;

                for (int hour = 9; hour < 17; hour++)
                {
                    slots.Add(new DateTime(day.Year, day.Month, day.Day, hour, 0, 0));
                    slots.Add(new DateTime(day.Year, day.Month, day.Day, hour, 30, 0));
                }
            }

            var booked = reservations
                .Where(r => r.DoctorName == doctorName)
                .Select(r => r.DateTime);

            return slots.Where(s => !booked.Contains(s)).ToList();
        }
    }
}