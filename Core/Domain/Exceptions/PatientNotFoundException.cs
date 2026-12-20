using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class PatientNotFoundException : NotFoundException
    {
        public PatientNotFoundException(int id) : base($"This Patient with id : {id} Not Found")
        {
            
        }
    }
}
