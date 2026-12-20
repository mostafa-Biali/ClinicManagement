using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class AppointmentNotFoundException : NotFoundException
    {
        public AppointmentNotFoundException(int id) : base($"Appointment with id {id} not Found")
        {
            
        }
        public AppointmentNotFoundException() : base("This Appointment Not Found")
        {
            
        }
    }
}
