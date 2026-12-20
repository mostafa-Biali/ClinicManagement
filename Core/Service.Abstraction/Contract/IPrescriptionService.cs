using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IPrescriptionService
    {
        //Get All Prescriptions
        Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync(int? medicalId , int? presItemId);
        //Get by Id Prescription 
        Task<PrescriptionDto> GetByIdPrescriptionAsync(int id);
        //Create Prescription 
        Task<PrescriptionDto> CreatePrescriptionAsync(PrescriptionRequest prescriptionDto);
        //Update Prescription
        Task<PrescriptionDto> UpdatePrescriptionAsync(int id, PrescriptionRequest prescriptionDto);
        //Delete Prescription
        Task<bool> RemovePrescription(int id);
    }
}
