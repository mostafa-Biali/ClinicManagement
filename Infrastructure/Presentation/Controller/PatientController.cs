using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class PatientController(IServiceManager _serviceManager) : ApiController
    {
        //Get All Paitent
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientResultDto>>> GetAllPatientAsync(int? appointId , int? medicalId)
       => Ok(await _serviceManager.PatientService.GetAllPatientsAsync(appointId , medicalId));
        //Get by id Patient
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PatientResultDto>> GetByIdPatientAsync(int id)
            => Ok(await _serviceManager.PatientService.GetByIdPatientAsync(id));
        // Post Create 
        [HttpPost("Create")]
        public async Task<ActionResult<PatientResultDto>> CreatePatientAsync([FromBody]PatientRequest patientRequest)
            =>Ok(await _serviceManager.PatientService.CreatePatientAsync(patientRequest));
        //Post Update
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PatientResultDto>> UpdatePatientAsync(int id, [FromBody] PatientRequest patientRequest)
            => Ok(await _serviceManager.PatientService.UpdatePatientAsync(id, patientRequest));
        //Post Delete 
        [HttpPatch("Deactivate")]
        public async Task<ActionResult<bool>> DeactivatePatientAsync(int id)
        {
            await _serviceManager.PatientService.DeactivatePatientAsync(id);
            return NoContent();
        }
        }
}
