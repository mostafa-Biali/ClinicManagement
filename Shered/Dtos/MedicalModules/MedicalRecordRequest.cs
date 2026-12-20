using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public record MedicalRecordRequest
    {
        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
    }
}
