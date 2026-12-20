using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.MedicalModules
{
    public  record MedicationDto
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string ActiveIngredient { get; init; } = string.Empty;
        public string Strength { get; init; } = string.Empty;
        public string DosageForm { get; init; } = string.Empty;
        public bool IsActive { get; init; } 
       
    }
}
