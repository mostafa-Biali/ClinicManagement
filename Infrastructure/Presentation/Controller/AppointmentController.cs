using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class AppointmentController(IServiceManager _serviceManager) : ApiController
    {
        //GetAllAppointmentAsync
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllAppointmentsAsync(int? patientId, int? doctorId)
            => Ok(await _serviceManager.appointmentService.GetAllAppointmentsAsync(patientId, doctorId));
        //GetByIdAppointmentAsync
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> GetByIdAppointmentAsync(int id)
            => Ok(await _serviceManager.appointmentService.GetByIdAppointmentAsync(id));
        //Create Apponitment
        [HttpPost("Create")]
        public async Task<ActionResult<AppointmentDto>> CreateAppointmentAsync([FromBody]AppointmentRequest appointmentRequest)
            =>Ok(await _serviceManager.appointmentService.CreateAppointmentAsync(appointmentRequest));
        //Update Appointment
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> UpdateAppointmentAsync(int id,[FromBody] AppointmentRequest appointmentRequest)
            => Ok(await _serviceManager.appointmentService.UpdateAppointmentAsync(id, appointmentRequest));
        //Delete Appointment
        [HttpDelete]
        public async Task<ActionResult<bool>> CancelAppointment(int id)
            => Ok(await _serviceManager.appointmentService.RemoveAppointment(id));

    }
}
