using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.MedicalModules
{
    public class Medication : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActiveIngredient { get; set; } = string.Empty;
        public string Strength { get; set; } = string.Empty;
        public DosageForm DosageForm { get; set; } = DosageForm.Capsule;
        public bool IsActive { get; set; } = true;
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();

    }
}
