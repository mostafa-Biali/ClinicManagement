using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class MedicalRecordNotFoundException : NotFoundException
    {
        public MedicalRecordNotFoundException(int id) : base($"Medical Record Wirh Id {id} not found")
        {
            
        }
    }
}
