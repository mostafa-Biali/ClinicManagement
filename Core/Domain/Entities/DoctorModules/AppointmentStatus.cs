using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.DoctorModules
{
    public enum AppointmentStatus
    {
        Scheduled,
        Confirmed,
        Completed,
        Cancelled,
        NoShow
    }
}
