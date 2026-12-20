using AutoMapper;
using Domain.Contract;
using Domain.Entities.MedicalModules;
using Domain.Exceptions;
using Service.Abstraction.Contract;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class MedicationService(IUnitOfWork _unitOfWork , IMapper _mapper) : IMedicationService
    {
        public async Task<MedicationDto> CreateMedicationAsync(MedicationDto medicationDto)
        {
            if (medicationDto is null)
                throw new MedicationNotFoundException();
            var mappRequest = _mapper.Map<Medication>(medicationDto);
            await _unitOfWork.GetRepository<Medication, int>().AddAsync(mappRequest);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<MedicationDto>(mappRequest);
        }

        public async Task<IEnumerable<MedicationDto>> GetAllMedicationAsync()
        {
            var getAll = await _unitOfWork.GetRepository<Medication, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<MedicationDto>>(getAll);
        }

        public async Task<MedicationDto> GetByIdMedicationAsync(int id)
        {
            var medication = await _unitOfWork.GetRepository<Medication , int>().GetByIdAsync(id) ?? throw new MedicationNotFoundException(id);
            return _mapper.Map<MedicationDto>(medication);
        }

        public async Task<bool> RemoveMedication(int id)
        {
            var medication = await _unitOfWork.GetRepository<Medication , int>().GetByIdAsync(id) ?? throw new MedicationNotFoundException(id);
            _unitOfWork.GetRepository<Medication, int>().Remove(medication);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<MedicationDto> UpdateMedicationAsync(int id, MedicationDto medicationDto)
        {
            if (medicationDto is null)
                throw new MedicationNotFoundException();
            var checkId = await _unitOfWork.GetRepository<Medication, int>().GetByIdAsync(id) ?? throw new MedicationNotFoundException(id);
            var mappUpdate = _mapper.Map(medicationDto, checkId);

            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<MedicationDto>(mappUpdate);
        }
    }
}
