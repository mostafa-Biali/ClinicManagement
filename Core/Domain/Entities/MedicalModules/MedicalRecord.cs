using Domain.Entities.DoctorModules;
using Domain.Entities.PatientsModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.MedicalModules
{
    public class MedicalRecord : BaseEntity<int>
    {
        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public Doctor Doctor { get; set; }
        public int DoctorId { get; set; }
        public Patient Patient { get; set; }
        public int PatientId { get; set; }
        public Prescription? Prescription { get; set; }

    }
}
