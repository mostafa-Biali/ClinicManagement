using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class DepartmentController(IServiceManager _serviceManager) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAllDepartmentAsync(int? doctorId)
            => Ok(await _serviceManager.departmentService.GetAllDepartmentsAsync(doctorId));
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DepartmentDto>> GetByIdDepartmentAsync(int id)
            => Ok(await _serviceManager.departmentService.GetByIdDepartmentAsync(id));
        [HttpPost("Create")]
        public async Task<ActionResult<DepartmentDto>> CreateDepartmentAsync([FromBody] DepartmentRequest departmentDto)
            => Ok(await _serviceManager.departmentService.CreateDepartmentAsync(departmentDto));
        [HttpDelete]
        public async Task<ActionResult<bool>> RemoveDepartment(int id)
            => Ok(await _serviceManager.departmentService.RemoveDepartment(id));           
    }
}
