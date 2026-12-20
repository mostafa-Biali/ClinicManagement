using AutoMapper;
using Domain.Contract;
using Domain.Entities.DoctorModules;
using Domain.Exceptions;
using Service.Abstraction.Contract;
using Service.Specification;
using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class DoctorService(IUnitOfWork _unitOfWork , IMapper _mapper) : IDoctorService
    {
        public async Task<DoctorResultDto> CreateDoctorAsync(DoctorRequest doctorRequest)
        {
            ArgumentNullException.ThrowIfNull(doctorRequest);
            var mapprequest = _mapper.Map<Doctor>(doctorRequest);
            await _unitOfWork.GetRepository<Doctor, int>().AddAsync(mapprequest);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DoctorResultDto>(mapprequest);
        }

        public async Task<bool> DeactivateDoctorAsync(int id)
        {
            var doctorId = await _unitOfWork.GetRepository<Doctor , int>().GetByIdAsync(id) ?? throw new DoctorNotFoundException(id);
            doctorId.IsActive = false;
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<DoctorResultDto>> GetAllDoctorsAsync(int? deptId , int? appointId, int? medicalId)
        {
            var specification = new DoctorByDepartmentSpecification(deptId , appointId, medicalId);
            var doctor = await _unitOfWork.GetRepository<Doctor , int>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<DoctorResultDto>>(doctor);
        }

        public async Task<DoctorResultDto> GetByIdDoctorAsync(int id)
        {
            var specification = new DoctorByDepartmentSpecification(id);
            var doctorId = await _unitOfWork.GetRepository<Doctor , int>().GetByIdAsync(specification) ?? throw new DoctorNotFoundException(id);
            return _mapper.Map<DoctorResultDto>(doctorId);
        }

        public async Task<DoctorResultDto> UpdateDoctorAsync(int id, DoctorRequest doctorRequest)
        {
            if (doctorRequest is null)
                throw new DoctorNotFoundException(id);

            var doctorId = await _unitOfWork.GetRepository<Doctor , int>().GetByIdAsync(id) ?? throw new DoctorNotFoundException(id);
          
            var mappRequest = _mapper.Map(doctorRequest, doctorId);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DoctorResultDto>(mappRequest);
        } 
    }
}
