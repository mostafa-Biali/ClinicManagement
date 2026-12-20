using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public record AppointmentRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateAndTimeOfAppointment { get; set; }
        public string AppointmentStatus { get; set; } = string.Empty; 
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
    }
}
