using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class DoctorNotFoundException : NotFoundException
    {
        public DoctorNotFoundException(int id) : base($"Doctor With Id {id} Not found")
        {
            
        }
    }
}
