using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IAppointmentService
    {
        //Get All Appointments
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync(int? patientId, int? doctorId);
        //Get By Id Appointment
        Task<AppointmentDto> GetByIdAppointmentAsync(int id);
        //Create Appointment 
        Task<AppointmentDto> CreateAppointmentAsync(AppointmentRequest appointmentRequest);
        // Update Appointment
        Task<AppointmentDto> UpdateAppointmentAsync(int id, AppointmentRequest appointmentRequest);
        // Delete Appointment
        Task<bool> RemoveAppointment(int id);
    }
}
