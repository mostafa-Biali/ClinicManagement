using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class DepartmentNotFoundException : NotFoundException
    {
        public DepartmentNotFoundException() : base($"Department is null")
        {
            
        }
        public DepartmentNotFoundException(int id) : base($"Department With id {id} not Found")
        {
            
        }
    }
}
