using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Shared.Dtos;
using Domain.Entities;
namespace Service.MappingProfiles
{
    public class DataSignalProfile : Profile
    {
        public DataSignalProfile()
        {
            CreateMap<DataSignal, DataSignalDto>().ReverseMap();
            
        }
    }
}
