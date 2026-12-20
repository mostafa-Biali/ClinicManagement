using Domain.Entities.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace Service.Specification
{
    public class DepartmentByIdSepcification : BaseSpecification<Department , int>
    {
        public DepartmentByIdSepcification(int id) : base(d => d.Id == id)
        {
            AddInclude(query => query.Include(d => d.Doctors).ThenInclude(d => d.Appointments));

        }
    }
}
