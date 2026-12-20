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
    public class AppointmentService(IUnitOfWork _unitOfWork , IMapper _mapper) : IAppointmentService
    {
        public async Task<AppointmentDto> CreateAppointmentAsync(AppointmentRequest appointmentRequest)
        {
            if (appointmentRequest is null)
                throw new AppointmentNotFoundException();
            var mappRequest = _mapper.Map<Appointment>(appointmentRequest);
            await _unitOfWork.GetRepository<Appointment, int>().AddAsync(mappRequest);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<AppointmentDto>(mappRequest);
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync(int? patientId, int? doctorId)
        {
            var specification = new AppointmentByPatientAndDoctorSpecification(patientId, doctorId);
            var appointments = await _unitOfWork.GetRepository<Appointment, int>().GetAllAsync(specification);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }

        public async Task<AppointmentDto> GetByIdAppointmentAsync(int id)
        {
            var specification = new AppointmentByPatientAndDoctorSpecification(id);
            var appointments = await _unitOfWork.GetRepository<Appointment, int>().GetByIdAsync(specification) ?? throw new AppointmentNotFoundException(id);
            return _mapper.Map<AppointmentDto>(appointments);
        }

        public async Task<bool> RemoveAppointment(int id)
        {
            var appointment = await _unitOfWork.GetRepository<Appointment, int>().GetByIdAsync(id) ?? throw new AppointmentNotFoundException(id);
             _unitOfWork.GetRepository<Appointment, int>().Remove(appointment);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<AppointmentDto> UpdateAppointmentAsync(int id, AppointmentRequest appointmentRequest)
        {
            var checkId = await _unitOfWork.GetRepository<Appointment, int>().GetByIdAsync(id) ?? throw new AppointmentNotFoundException(id);
            if(appointmentRequest is null)
                throw new AppointmentNotFoundException();
            var mappRequest = _mapper.Map<Appointment>(appointmentRequest);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<AppointmentDto>(mappRequest);
        }
    }
}
