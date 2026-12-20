using Domain.Entities.PatientsModules;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace Service.Specification
{
    public class PatientByAppointmentAndMedicalRecordSpecification : BaseSpecification<Patient , int>
    {
        public PatientByAppointmentAndMedicalRecordSpecification(int? appointId , int? medicalId) :
            base(p => (!appointId.HasValue || p.Appointments.Any(item => item.Id == appointId)) && 
            (!medicalId.HasValue ||p.MedicalRecords.Any(item =>item.Id == medicalId) ))
        {
            AddInclude(query => query.Include(p => p.MedicalRecords).ThenInclude(p => p.Prescription).ThenInclude(p => p.PrescriptionItems).ThenInclude(p => p.Medication));
            AddInclude(query => query.Include(p => p.Appointments).ThenInclude(p => p.Doctor).ThenInclude(p => p.Department));

        }
        public PatientByAppointmentAndMedicalRecordSpecification(int id) : base(p => p.Id == id)
        {
            AddInclude(query => query.Include(p => p.MedicalRecords).ThenInclude(p => p.Prescription).ThenInclude(p => p.PrescriptionItems).ThenInclude(p => p.Medication));
            AddInclude(query => query.Include(p => p.Appointments).ThenInclude(p => p.Doctor).ThenInclude(p => p.Department));
        }
    }
}
