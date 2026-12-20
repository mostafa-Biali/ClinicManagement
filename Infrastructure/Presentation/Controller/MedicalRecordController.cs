using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class MedicalRecordController(IServiceManager _serviceManager) : ApiController
    {
        //Get AllMedicalRecord
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalRecordDto>>> GetAllMedicalRecordAsync(int? patientId , int? doctorId)
            => Ok(await _serviceManager.medicalRecord.GetAllMedicalRecordAsync(patientId , doctorId));
        //Get By Id MedicalRecord
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MedicalRecordDto>> GetByIdMedicalRecordAsync(int id)
            => Ok(await _serviceManager.medicalRecord.GetByIdMedicalRecordAsync(id));
        //Post Create MedicalRecord   
        [HttpPost("Create")]
        public async Task<ActionResult<MedicalRecordDto>> CreateMedicalRecordAsync([FromBody] MedicalRecordRequest medicalRecord)
            => Ok(await _serviceManager.medicalRecord.CreateMedicalRecordAsync(medicalRecord));
        //post Update MedicalRecord
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MedicalRecordDto>> UpdateMedicalRecordAsync(int id, [FromBody] MedicalRecordRequest medicalRecord)
            => Ok(await _serviceManager.medicalRecord.UpdateMedicalRecordAsync(id, medicalRecord));
        //Delete remove MedicalRecord
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> RemoveMedicalRecordAsync(int id)
        {
            await _serviceManager.medicalRecord.RemoveMedicalRecordAsync(id);
            return NoContent();
        }
    }
}
