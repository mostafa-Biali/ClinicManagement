using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class DoctorController(IServiceManager _serviceManager) : ApiController
    {
        //Get All Doctors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResultDto>>> GetAllDoctorsAsync(int? deptId, int? appointId, int? medicalId)
            => Ok(await _serviceManager.doctorService.GetAllDoctorsAsync(deptId , appointId , medicalId));
        //Get By Id Doctor 
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorResultDto>> GetByIdDoctorAsync(int id)
            => Ok(await _serviceManager.doctorService.GetByIdDoctorAsync(id));
        //Post Create Doctor
        [HttpPost("Create")]
        public async Task<ActionResult<DoctorResultDto>> CreateDoctorAsync([FromBody] DoctorRequest doctorRequest)
            => Ok(await _serviceManager.doctorService.CreateDoctorAsync(doctorRequest));
        //post Update Doctor
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DoctorResultDto>> UpdateDoctorAsync(int id ,[FromBody] DoctorRequest doctorRequest)
            => Ok(await _serviceManager.doctorService.UpdateDoctorAsync(id ,doctorRequest));
        //Post DeactivateDoctorAsync
        [HttpPost("Deactive")]
        public async Task<ActionResult<bool>> DeactivateDoctorAsync(int id)
        => Ok(await _serviceManager.doctorService.DeactivateDoctorAsync(id));
    }
}
