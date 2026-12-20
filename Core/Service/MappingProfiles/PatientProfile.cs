using AutoMapper;
using Domain.Entities.MedicalModules;
using Domain.Entities.PatientsModules;
using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfiles
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Address , AddressDto>().ReverseMap();
            CreateMap<PatientRequest, Patient>();
            CreateMap<Patient, PatientResultDto>()
                .ForMember(des => des.Gender, option => option.MapFrom(src => src.Gender.ToString()));
               
        }
    }
}
