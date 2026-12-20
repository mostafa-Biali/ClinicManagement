using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.DoctorModules
{
    public class Department : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    }
}
