using AutoMapper;
using Domain.Contract;
using Domain.Entities.PatientsModules;
using Domain.Exceptions;
using Service.Abstraction.Contract;
using Service.Specification;
using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class PatientService(IMapper _mapper , IUnitOfWork _unitOfWork) : IPatientService
    {
        public async Task<PatientResultDto> CreatePatientAsync(PatientRequest patientRequest)
        {
                ArgumentNullException.ThrowIfNull(patientRequest);
            
                var mappedPatient = _mapper.Map<Patient>(patientRequest);
                    await _unitOfWork.GetRepository<Patient, int>().AddAsync(mappedPatient);
                    await _unitOfWork.SaveChangesAsync();
            
            return _mapper.Map<PatientResultDto>(mappedPatient);
        }

        public async Task<bool> DeactivatePatientAsync(int id)
        {
            var patient =await _unitOfWork.GetRepository<Patient, int>().GetByIdAsync(id) ??
                throw new PatientNotFoundException(id);
            if (!patient.IsActive)
                return false;

            patient.IsActive = false;
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PatientResultDto>> GetAllPatientsAsync(int? appointId, int? medicalId)
        {
            var specification = new PatientByAppointmentAndMedicalRecordSpecification(appointId, medicalId);
           var patients = await _unitOfWork.GetRepository<Patient, int>().GetAllAsync(specification);
          return _mapper.Map<IEnumerable<PatientResultDto>>(patients);
           
        }

        public async Task<PatientResultDto> GetByIdPatientAsync(int id)
        {
            var specification = new PatientByAppointmentAndMedicalRecordSpecification(id);

            var patientId = await _unitOfWork.GetRepository<Patient, int>().GetByIdAsync(specification) ?? throw new PatientNotFoundException(id);
            return  _mapper.Map<PatientResultDto>(patientId);

        }

        public async Task<PatientResultDto> UpdatePatientAsync(int id, PatientRequest patientRequest)
        {
           if(id <= 0)
            {
                throw new PatientNotFoundException(id);
            }
           
           var patient =  await _unitOfWork.GetRepository<Patient, int>().GetByIdAsync(id) ?? throw new PatientNotFoundException(id);
            var mappPatient = _mapper.Map(patientRequest , patient);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PatientResultDto>(mappPatient);
        }
    }
}
