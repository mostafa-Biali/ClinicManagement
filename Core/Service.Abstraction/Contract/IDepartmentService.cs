using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IDepartmentService
    {
        //GetAllDepartmewnts
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(int? doctorId);
        //GetbyidDepartment
        Task<DepartmentDto> GetByIdDepartmentAsync(int id);
        //CreateDepartment
        Task<DepartmentDto> CreateDepartmentAsync(DepartmentRequest departmentDto);
        //DeleteDepartment
        Task<bool> RemoveDepartment(int id);
    }
}
