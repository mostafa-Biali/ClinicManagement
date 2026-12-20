using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IMedicalRecordService
    {
        //Get All MediaclRecord
        Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordAsync(int? patientId , int? doctorId);
        //Get By Id MedicalRecord
        Task<MedicalRecordDto> GetByIdMedicalRecordAsync(int id);
        // Create MediaclRecord
        Task<MedicalRecordDto> CreateMedicalRecordAsync(MedicalRecordRequest medicalRecord);
        //Update MediaclRecord
        Task<MedicalRecordDto> UpdateMedicalRecordAsync(int id , MedicalRecordRequest medicalRecord);
        //Delete MadicalRecord
         Task<bool> RemoveMedicalRecordAsync(int id);
    }
}
