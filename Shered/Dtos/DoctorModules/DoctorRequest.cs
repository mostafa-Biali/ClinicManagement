
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public record DoctorRequest
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Specialty { get; init; } = string.Empty;
        [EmailAddress]
        public string Email { get; init; } = string.Empty;
        [Phone]
        public string PhoneNumber { get; init; } = string.Empty;
        public int? DepartmentId { get; set; }
    }
}
