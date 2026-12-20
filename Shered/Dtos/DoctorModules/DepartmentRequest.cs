using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public record DepartmentRequest
    {
        public string Name { get; init; } = string.Empty;
    }
}
