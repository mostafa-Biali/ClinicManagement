using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public record PrescriptionDto
    {
        public int MedicalRecordId { get; init; }
        public ICollection<PrescriptionItemDto> PrescriptionItems { get; init; } = new List<PrescriptionItemDto>();
    }
}
