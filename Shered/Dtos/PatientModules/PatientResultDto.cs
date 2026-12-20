
using Shared.Dtos.DoctorModules;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.Dtos.PatientModule
{
    public record PatientResultDto
    {
        public int Id { get; init; }
        public string FirstName { get; init; } = string.Empty; 
        public string LastName { get; init; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public DateTime DateOfBirth { get; init; }
        public string Gender { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public AddressDto Address { get; init; } = new();
        public bool IsActive { get; init; }
        // Appointment 
        public ICollection<AppointmentDto> Appointments { get; init; } = new List<AppointmentDto>();
        //MedicalRecord
        public ICollection<MedicalRecordDto> MedicalRecords { get; init; } = new List<MedicalRecordDto>();
    }
}
