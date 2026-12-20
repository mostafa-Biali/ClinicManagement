using Shared.Dtos.MedicalModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IMedicationService
    {
        Task<IEnumerable<MedicationDto>> GetAllMedicationAsync();
        Task<MedicationDto> GetByIdMedicationAsync(int id);
        Task<MedicationDto> CreateMedicationAsync(MedicationDto medicationDto);
        Task<MedicationDto> UpdateMedicationAsync(int id,MedicationDto medicationDto);
        Task<bool> RemoveMedication(int id);

    }
}
