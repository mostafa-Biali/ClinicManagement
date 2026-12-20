using AutoMapper;
using Domain.Contract;
using Service.Abstraction.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class ServiceManager(IUnitOfWork _unitOfWork ,IMapper _mapper) : IServiceManager
    {
        public Lazy<IPatientService> _patientService = new Lazy<IPatientService>(() => new PatientService(_mapper , _unitOfWork));
        public Lazy<IMedicalRecordService> _medicalRecordService = new Lazy<IMedicalRecordService>(() => new MedcalRecordService(_unitOfWork , _mapper));
        public Lazy<IDoctorService> _doctorService = new Lazy<IDoctorService>(() => new DoctorService(_unitOfWork , _mapper));
        public Lazy<IDepartmentService> _departmentService = new Lazy<IDepartmentService>(() => new DepartmentService(_unitOfWork , _mapper));
        public Lazy<IAppointmentService> _appointmentService = new Lazy<IAppointmentService>(() => new  AppointmentService(_unitOfWork , _mapper));
        public Lazy<IPrescriptionService> _prescriptionService = new Lazy<IPrescriptionService>(() => new PrescriptionService(_unitOfWork, _mapper));
        public Lazy<IMedicationService> _medicationService = new Lazy<IMedicationService>(() => new MedicationService(_unitOfWork , _mapper));
        public Lazy<IDataSignalService> _dataSignalService = new Lazy<IDataSignalService>(() => new DataSignalService(_unitOfWork , _mapper));
        public IPatientService PatientService => _patientService.Value;

        public IMedicalRecordService medicalRecord => _medicalRecordService.Value;

        public IDoctorService doctorService => _doctorService.Value;

        public IDepartmentService departmentService => _departmentService.Value;

        public IAppointmentService appointmentService => _appointmentService.Value;

        public IPrescriptionService prescriptionService => _prescriptionService.Value;

        public IMedicationService medicationService => _medicationService.Value;

        public IDataSignalService dataSignalService => _dataSignalService.Value;
    }
}
