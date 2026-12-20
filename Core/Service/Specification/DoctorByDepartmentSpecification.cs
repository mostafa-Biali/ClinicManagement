using Domain.Entities;
using Domain.Entities.DoctorModules;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Service.Specification
{
    public class DoctorByDepartmentSpecification : BaseSpecification<Doctor, int>
    {
        public DoctorByDepartmentSpecification(int? deptId,int? appointId , int? medicalId) 
            : base(d =>(!deptId.HasValue || d.DepartmentId == deptId) && (!appointId.HasValue || d.Appointments.Any(i => i.Id == appointId)) &&
            (!medicalId.HasValue || d.MedicalRecords.Any(i => i.Id == medicalId)))
        {
            AddIncludes(d => d.Department);
            AddInclude(query => query.Include(d => d.Appointments).ThenInclude(d => d.Patient));
            AddInclude(query => query.Include(d => d.MedicalRecords).ThenInclude(d => d.Patient));
        }
        public DoctorByDepartmentSpecification(int? id) : base (d => d.Id == id)
        {
            AddIncludes(d => d.Department);
            AddInclude(query => query.Include(d => d.Appointments).ThenInclude(d => d.Patient));
            AddInclude(query => query.Include(d => d.MedicalRecords).ThenInclude(d => d.Patient));
        }
      
    }
}
