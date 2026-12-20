using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class MedicationController(IServiceManager _serviceManager) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicationDto>>> GetAllMedicationsAsync()
            => Ok(await _serviceManager.medicationService.GetAllMedicationAsync());
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MedicationDto>> GetByIdMedicationAsync(int id)
            => Ok(await _serviceManager.medicationService.GetByIdMedicationAsync(id));
        [HttpPost("Create")]
        public async Task<ActionResult<MedicationDto>> CreateMedicationAsync([FromBody] MedicationDto medicationDto)
            => Ok(await _serviceManager.medicationService.CreateMedicationAsync(medicationDto));
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MedicationDto>> UpdateMedicationAsync(int id, [FromBody] MedicationDto medicationDto)
            => Ok(await _serviceManager.medicationService.UpdateMedicationAsync(id, medicationDto));
        [HttpDelete]
        public async Task<ActionResult<bool>> RemoveMedicationAsync(int id)
            => Ok(await _serviceManager.medicationService.RemoveMedication(id));
    }
}
