using Domain.Entities.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Service.Specification
{
    public class PrescriptionByMedicalRecordSpecification : BaseSpecification<Prescription , int>
    {
        public PrescriptionByMedicalRecordSpecification(int? medicalId , int? presItemId) 
            : base(p =>(!medicalId.HasValue || p.MedicalRecordId == medicalId) && (!presItemId.HasValue || p.PrescriptionItems.Any(item => item.Id == presItemId)))
        {
            AddIncludes(p => p.MedicalRecord);
            AddInclude(query => query.Include(p => p.PrescriptionItems).ThenInclude(pi => pi.Medication));
            

        }
        public PrescriptionByMedicalRecordSpecification(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.MedicalRecord);
            AddInclude(query => query.Include(p => p.PrescriptionItems).ThenInclude(pi => pi.Medication));

        }
    }
}
