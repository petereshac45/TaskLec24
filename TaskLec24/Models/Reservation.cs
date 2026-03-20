using System;

namespace TaskLec24.Models
{
    public class Reservation
    {
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime DateTime { get; set; }
    }
}
