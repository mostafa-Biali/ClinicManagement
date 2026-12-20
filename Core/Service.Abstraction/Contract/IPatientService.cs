using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IPatientService
    {
        //GetAllPatients
        Task<IEnumerable<PatientResultDto>> GetAllPatientsAsync(int? appointId ,int? medicalId);
        //GetByIdPatient
        Task<PatientResultDto> GetByIdPatientAsync(int id);
        //CreatePatient
        Task<PatientResultDto> CreatePatientAsync(PatientRequest patientRequest);
        //UpdatePatient
        Task<PatientResultDto> UpdatePatientAsync(int id,PatientRequest patientRequest);
        //SoftDeletePatient
        Task<bool> DeactivatePatientAsync(int id);

    }
}
