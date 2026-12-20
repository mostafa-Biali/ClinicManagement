using AutoMapper;
using Domain.Entities.MedicalModules;
using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfiles
{
    public class MedicalProfile : Profile
    {
        public MedicalProfile()
        {
            CreateMap<Prescription, PrescriptionDto>().ReverseMap();
            CreateMap<Prescription, PrescriptionRequest>().ReverseMap();

            CreateMap<Medication, MedicationDto>().ReverseMap()
                .ForMember(des => des.DosageForm, option => option.MapFrom(src => src.DosageForm.ToString()));
            
            CreateMap<PrescriptionItem , PrescriptionItemDto>()
                .ForMember(des => des.PrescriptionId , option => option.MapFrom(src => src.Prescription.Id))
                .ForMember(des => des.MedicationName , option => option.MapFrom(src => src.Medication.Name));
            CreateMap<PrescriptionItemRequest, PrescriptionItem>();
            CreateMap<PrescriptionItem , PrescriptionItemRequest>()
                .ForMember(des => des.PrescriptionId , option => option.MapFrom(src => src.Prescription.Id))
                .ForMember(des => des.MedicationId , option => option.MapFrom(src => src.Medication.Id));
            
            CreateMap<MedicalRecord, MedicalRecordRequest>().ReverseMap()
                .ForMember(des => des.DoctorId , option => option.MapFrom(src => src.DoctorId))
                .ForMember(des => des.PatientId , option => option.MapFrom(src => src.PatientId));
            CreateMap<MedicalRecord, MedicalRecordDto>()
                .ForMember(des => des.DoctorName, option => option.MapFrom(src => src.Doctor.FirstName + " " + src.Doctor.LastName))
                .ForMember(des => des.PatientName, option => option.MapFrom(src => src.Patient.FirstName + " " + src.Patient.LastName)).ReverseMap();
            
        }
    }
}
