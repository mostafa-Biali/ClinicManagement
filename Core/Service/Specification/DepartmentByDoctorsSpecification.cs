using Domain.Entities.DoctorModules;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Specification
{
    public class DepartmentByDoctorsSpecification : BaseSpecification<Department , int>
    {
        public DepartmentByDoctorsSpecification(int? doctorId) : base(d => !doctorId.HasValue || d.Doctors.Any(i => i.Id == doctorId))
        {
            AddInclude(query => query.Include(d => d.Doctors).ThenInclude(d => d.Appointments));
        }
    }
}
