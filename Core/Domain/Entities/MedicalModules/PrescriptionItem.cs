using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.MedicalModules
{
    public class PrescriptionItem : BaseEntity<int>
    {
        public Prescription Prescription { get; set; }
        public int PrescriptionId { get; set; }
        public Medication Medication { get; set; }
        public int MedicationId { get; set; }
        public string Dosage { get; set; } = string.Empty ;
        public string Frequency { get; set; } = string.Empty ;
        public string Duration { get; set; } = string.Empty ;
        public string? Instructions { get; set; } 
    }
}
