using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IServiceManager
    {
        public IPatientService PatientService { get; }
        public IMedicalRecordService medicalRecord { get; }
        public IDoctorService doctorService { get; }
        public IDepartmentService departmentService { get; }
        public IAppointmentService appointmentService { get; }
        public IPrescriptionService prescriptionService { get; }
        public IMedicationService medicationService { get; }
        public IDataSignalService dataSignalService { get; }
    }
}
