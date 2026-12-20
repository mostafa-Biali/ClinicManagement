using AutoMapper;
using Domain.Entities.DoctorModules;
using Shared.Dtos.DoctorModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfiles
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Department, DepartmentDto>();
            CreateMap<DepartmentRequest, Department>();
            CreateMap<DoctorRequest, Doctor>().ReverseMap()
                .ForMember(des => des.DepartmentId , option => option.MapFrom(src => src.DepartmentId));
            CreateMap<Doctor, DoctorResultDto>()
                .ForMember(des => des.DepartmentName, option => option.MapFrom(src => src.Department == null ? null  : src.Department.Name));
            CreateMap<Appointment, AppointmentRequest>().ReverseMap()
                .ForMember(des => des.AppointmentStatus, option => option.MapFrom(src => src.AppointmentStatus.ToString()))
                .ForMember(des => des.DoctorId, option => option.MapFrom(src => src.DoctorId))
                .ForMember(des => des.PatientId, option => option.MapFrom(src => src.PatientId));
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(des => des.AppointmentStatus, option => option.MapFrom(src => src.AppointmentStatus.ToString()))
                .ForMember(des => des.PatientName, option => option.MapFrom(src => src.Patient.FirstName + " " + src.Patient.LastName))
                .ForMember(des => des.DoctorName, option => option.MapFrom(src => src.Doctor.FirstName + " " + src.Doctor.LastName));

        }
    }
}
