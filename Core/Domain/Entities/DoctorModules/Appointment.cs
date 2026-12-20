using Domain.Entities.PatientsModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.DoctorModules
{
    public class Appointment : BaseEntity<int>
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateAndTimeOfAppointment { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Scheduled;
        public Doctor Doctor { get; set; }
        public int DoctorId { get; set; }
        public Patient Patient { get; set; }
        public int PatientId { get; set; }
    }
}
