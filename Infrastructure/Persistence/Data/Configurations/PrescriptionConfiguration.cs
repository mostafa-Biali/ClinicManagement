using Domain.Entities.MedicalModules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.Configurations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasOne(p => p.MedicalRecord).WithOne(m => m.Prescription).HasForeignKey<Prescription>(p => p.MedicalRecordId);
            builder.HasMany(p => p.PrescriptionItems).WithOne(p => p.Prescription).HasForeignKey(pr => pr.PrescriptionId);


        }
    }
}
