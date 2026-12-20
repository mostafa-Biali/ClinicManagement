using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class MedicationNotFoundException : NotFoundException
    {
        public MedicationNotFoundException() : base("Medication Is NULL")
        {
            
        }
        public MedicationNotFoundException(int id) : base($"Medication with Id {id} not found")
        {
            
        }
    }
}
