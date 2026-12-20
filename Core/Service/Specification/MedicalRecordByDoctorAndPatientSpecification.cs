using Domain.Entities.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Specification
{
    public class MedicalRecordByDoctorAndPatientSpecification : BaseSpecification<MedicalRecord , int> 
    {
        public MedicalRecordByDoctorAndPatientSpecification(int? patientId , int? doctorId) :
            base(m => (!patientId.HasValue || m.PatientId == patientId) && (!doctorId.HasValue || m.DoctorId == doctorId) )
        {
            AddIncludes(m => m.Doctor);
            AddIncludes(m => m.Patient);
        }
        public MedicalRecordByDoctorAndPatientSpecification(int id) : base (m => m.Id == id)
        {
            AddIncludes(m => m.Doctor);
            AddIncludes(m => m.Patient);
        }
    }
}
