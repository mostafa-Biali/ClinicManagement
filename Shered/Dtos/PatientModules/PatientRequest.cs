

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;
using System.Text;

namespace Shared.Dtos.PatientModule
{
    public record PatientRequest
    {

        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public DateTime DateOfBirth { get; init; }
        public string Gender { get; init; } = string.Empty;
        [EmailAddress]
        public string Email { get; init; } = string.Empty;
        [Phone]
        public string PhoneNumber { get; init; } = string.Empty;
        public AddressDto Address { get; init; } = new();
    }
}
