using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class PrescriptionController(IServiceManager _serviceManager) : ApiController
    {
        //Get All Prescriptions 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetAllPrescriptionsAsync(int? medicalId, int? presItemId)
            => Ok(await _serviceManager.prescriptionService.GetAllPrescriptionsAsync(medicalId , presItemId));
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PrescriptionDto>> GetByIdPrescriptionAsync(int id)
            => Ok(await _serviceManager.prescriptionService.GetByIdPrescriptionAsync(id));
        [HttpPost("Create")]
        public async Task<ActionResult<PrescriptionDto>> CreatePrescriptionAsync([FromBody]PrescriptionRequest prescriptionRequest)
            => Ok(await _serviceManager.prescriptionService.CreatePrescriptionAsync(prescriptionRequest));
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PrescriptionDto>> UpdatePrescriptionAsync(int id,[FromBody] PrescriptionRequest prescriptionRequest)
            => Ok(await _serviceManager.prescriptionService.UpdatePrescriptionAsync(id, prescriptionRequest));
        [HttpDelete]
        public async Task<ActionResult<bool>> RemovePrescriptionAsync(int id)
            => Ok(await _serviceManager.prescriptionService.RemovePrescription(id));
    }
}
