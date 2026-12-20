using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public record PrescriptionRequest
    {
        public int MedicalRecordId { get; set; }
        public ICollection<PrescriptionItemRequest> PrescriptionItems { get; init; }
    = new List<PrescriptionItemRequest>();
    }
}
