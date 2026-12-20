using Domain.Entities.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.DoctorModules
{
    public class Doctor : BaseEntity<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public Department? Department { get; set; }
        public int? DepartmentId { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    }
}
