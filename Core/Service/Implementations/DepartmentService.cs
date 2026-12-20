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
    public class DepartmentService(IUnitOfWork _unitOfWork , IMapper _mapper) : IDepartmentService
    {
        public async Task<DepartmentDto> CreateDepartmentAsync(DepartmentRequest departmentDto)
        {
            if (departmentDto is null)
                throw new DepartmentNotFoundException();
            var mappDepartment = _mapper.Map<Department>(departmentDto);
           await _unitOfWork.GetRepository<Department, int>().AddAsync(mappDepartment);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DepartmentDto>(mappDepartment);
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(int? doctorId)
        {
            var specification = new DepartmentByDoctorsSpecification(doctorId);
            var departments = await _unitOfWork.GetRepository<Department, int>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }

        public async Task<DepartmentDto> GetByIdDepartmentAsync(int id)
        {
            var specification = new DepartmentByIdSepcification(id);
            var departmentId = await _unitOfWork.GetRepository<Department , int>().GetByIdAsync(specification) ?? throw new DepartmentNotFoundException(id);
            return _mapper.Map<DepartmentDto>(departmentId);
        }

        public async Task<bool> RemoveDepartment(int id)
        {
            var department = await _unitOfWork.GetRepository<Department, int>().GetByIdAsync(id) ?? throw new DepartmentNotFoundException(id);
            _unitOfWork.GetRepository<Department, int>().Remove(department);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
