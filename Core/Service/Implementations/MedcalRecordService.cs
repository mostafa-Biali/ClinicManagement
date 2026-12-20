using AutoMapper;
using Domain.Contract;
using Domain.Entities.MedicalModules;
using Domain.Entities.PatientsModules;
using Domain.Exceptions;
using Service.Abstraction.Contract;
using Service.Specification;
using Shared.Dtos.MedicalModules;
using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class MedcalRecordService(IUnitOfWork _unitOfWork , IMapper _mapper) : IMedicalRecordService
    {
        public async Task<MedicalRecordDto> CreateMedicalRecordAsync(MedicalRecordRequest medicalRecord)
        {
            var mappMedical = _mapper.Map<MedicalRecord>(medicalRecord);
            await _unitOfWork.GetRepository<MedicalRecord ,int>().AddAsync(mappMedical);
           await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<MedicalRecordDto>(mappMedical);
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordAsync(int? patientId, int? doctorId)
        {
            var specification = new MedicalRecordByDoctorAndPatientSpecification(patientId, doctorId);
          var medicalRecord =  await _unitOfWork.GetRepository<MedicalRecord, int>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<MedicalRecordDto>>(medicalRecord);
        }
        public async Task<MedicalRecordDto> GetByIdMedicalRecordAsync(int id)
        {
            var specification = new MedicalRecordByDoctorAndPatientSpecification(id);

            var medicalRecord = await _unitOfWork.GetRepository<MedicalRecord, int>().GetByIdAsync(specification);
            return medicalRecord is null ? throw new MedicalRecordNotFoundException(id) : _mapper.Map<MedicalRecordDto>(medicalRecord);
        }

        public async Task<bool> RemoveMedicalRecordAsync(int id)
        {
            var medicalRecord =await _unitOfWork.GetRepository<MedicalRecord, int>().GetByIdAsync(id) ??  throw new MedicalRecordNotFoundException(id);
             _unitOfWork.GetRepository<MedicalRecord, int>().Remove(medicalRecord);
           await _unitOfWork.SaveChangesAsync();
            return true;        
        }

        public async Task<MedicalRecordDto> UpdateMedicalRecordAsync(int id, MedicalRecordRequest medicalRecord)
        {

            var medicalId =await  _unitOfWork.GetRepository<MedicalRecord, int>().GetByIdAsync(id) ??  throw new MedicalRecordNotFoundException(id);
            var mappMedicalUpdate = _mapper.Map(medicalRecord , medicalId);

            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<MedicalRecordDto>(medicalId);

        }
    }
}
