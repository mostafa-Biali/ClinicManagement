using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.PatientModule
{
    public record AddressDto
    {

        public string? Country { get; init; }
        public string? City { get; init; }
        public string? Street { get; init; }
    }
}
