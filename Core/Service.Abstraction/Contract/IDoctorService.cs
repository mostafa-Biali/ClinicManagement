using Shared.Dtos.DoctorModules;
using Shared.Dtos.PatientModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IDoctorService
    {
        //GetAllDoctor
        Task<IEnumerable<DoctorResultDto>> GetAllDoctorsAsync(int? deptId , int? appointId, int? medicalId);
        ////GetByIdDoctor
        Task<DoctorResultDto> GetByIdDoctorAsync(int id);
        ////CreateDoctor
        Task<DoctorResultDto> CreateDoctorAsync(DoctorRequest doctorRequest);
        ////UpdateDoctor
        Task<DoctorResultDto> UpdateDoctorAsync(int id,DoctorRequest doctorRequest);
        ////SoftDeleteDoctor
        Task<bool> DeactivateDoctorAsync(int id);
    }
}
