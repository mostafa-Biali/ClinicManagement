using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public record PrescriptionItemRequest
    {
        public int PrescriptionId { get; init; }
        public int MedicationId { get; init; }
        public string Dosage { get; init; } = string.Empty;
        public string Frequency { get; init; } = string.Empty;
        public string Duration { get; init; } = string.Empty;
        public string? Instructions { get; init; }
    }
}
