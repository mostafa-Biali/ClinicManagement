using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class PrescriptionNotFoundException : NotFoundException
    {
        public PrescriptionNotFoundException(int id) : base($"Prescription with Id {id} Not found")
        {
            
        }
        public PrescriptionNotFoundException() : base($"This Prescription Is NULL")
        {
            
        }
    }
}
