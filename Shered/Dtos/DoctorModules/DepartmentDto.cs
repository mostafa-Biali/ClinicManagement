using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Shared.Dtos.DoctorModules
{
    public record DepartmentDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public ICollection<DoctorResultDto> Doctors { get; init; } = new List<DoctorResultDto>();
    }
}
