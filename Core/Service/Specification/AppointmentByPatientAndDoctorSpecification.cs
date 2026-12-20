using Domain.Entities.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Specification
{
    public class AppointmentByPatientAndDoctorSpecification : BaseSpecification<Appointment , int>
    {
        public AppointmentByPatientAndDoctorSpecification(int? patientId , int? doctorId) :
            base(a => (!patientId.HasValue || a.PatientId == patientId) && (!doctorId.HasValue || a.DoctorId == doctorId))
        {
            AddIncludes(a => a.Doctor);
            AddIncludes(a => a.Patient);
        }
        public AppointmentByPatientAndDoctorSpecification(int id) : base(a => a.Id == id)
        {
            AddIncludes(a => a.Doctor);
            AddIncludes(a => a.Patient);
        }
    }
}
