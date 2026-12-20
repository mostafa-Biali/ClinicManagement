using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public record MedicalRecordDto
    {
        public int Id { get; set; }
        public string Diagnosis { get; init; } = string.Empty;
        public string Notes { get; init; } = string.Empty;
        public DateTime RegistrationDate { get; init; }
        public string DoctorName { get; init; } = string.Empty;
        public string PatientName { get; init; } = string.Empty;


    }
}
