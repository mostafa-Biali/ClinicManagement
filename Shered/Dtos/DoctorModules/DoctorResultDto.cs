
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public class DoctorResultDto
    {
        public int Id { get; init; }

        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Specialty { get; init; } = string.Empty;
   
        public string Email { get; init; } = string.Empty;
        
        public string PhoneNumber { get; init; } = string.Empty;
        public bool IsActive { get; init; } 
        public string? DepartmentName { get; init; }
        public ICollection<AppointmentDto> Appointments { get; init; } = new List<AppointmentDto>();

        public ICollection<MedicalRecordDto> MedicalRecords { get; init; } = new List<MedicalRecordDto>();
    }
}
