using AutoMapper;
using Domain.Contract;
using Domain.Entities.DoctorModules;
using Domain.Entities.MedicalModules;
using Domain.Exceptions;
using Service.Abstraction.Contract;
using Service.Specification;
using Shared.Dtos.DoctorModules;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class PrescriptionService(IUnitOfWork _unitOfWork , IMapper _mapper) : IPrescriptionService
    {
        public async Task<PrescriptionDto> CreatePrescriptionAsync(PrescriptionRequest prescriptionDto)
        {
            if (prescriptionDto is null)
                throw new PrescriptionNotFoundException();
            var mappPrescription = _mapper.Map<Prescription>(prescriptionDto);
           
                await _unitOfWork.GetRepository<Prescription , int>().AddAsync(mappPrescription);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PrescriptionDto>(mappPrescription);
        }

        public async Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync(int? medicalId , int? presItemId)
        {
            var specificationPrescription = new PrescriptionByMedicalRecordSpecification(medicalId , presItemId);
            var precriptions = await _unitOfWork.GetRepository<Prescription, int>().GetAllAsync(specificationPrescription);
        
            return _mapper.Map<IEnumerable<PrescriptionDto>>(precriptions);
        }

        public async Task<PrescriptionDto> GetByIdPrescriptionAsync(int id)
        {
            var specification = new PrescriptionByMedicalRecordSpecification(id) ?? throw new PrescriptionNotFoundException(id);
            var precription = await _unitOfWork.GetRepository<Prescription, int>().GetByIdAsync(specification);
            return _mapper.Map<PrescriptionDto>(precription);
        }

        public async Task<bool> RemovePrescription(int id)
        {
            var precriptionId = await _unitOfWork.GetRepository<Prescription, int>().GetByIdAsync(id) ?? throw new PrescriptionNotFoundException(id);
            _unitOfWork.GetRepository<Prescription, int>().Remove(precriptionId);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PrescriptionDto> UpdatePrescriptionAsync(int id, PrescriptionRequest prescriptionDto)
        {
            if (prescriptionDto is null)
                throw new PrescriptionNotFoundException();

            var precriptionId = await _unitOfWork.GetRepository<Prescription, int>().GetByIdAsync(id) ?? throw new PrescriptionNotFoundException(id);

            var mappRequest = _mapper.Map(prescriptionDto, precriptionId);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PrescriptionDto>(mappRequest); 
        }
    }
}
