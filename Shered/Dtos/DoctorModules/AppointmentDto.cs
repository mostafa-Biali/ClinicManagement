using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public record AppointmentDto 
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public DateTime DateAndTimeOfAppointment { get; init; }
        public string AppointmentStatus { get; init; } = string.Empty; 
        public string DoctorName { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;

    }
}
