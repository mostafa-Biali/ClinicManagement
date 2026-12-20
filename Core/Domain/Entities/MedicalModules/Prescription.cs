using Domain.Entities.DoctorModules;
using Domain.Entities.PatientsModules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.MedicalModules
{
    public class Prescription : BaseEntity<int>
    {

        public MedicalRecord MedicalRecord { get; set; }
        public int MedicalRecordId { get; set; }

        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }
}
