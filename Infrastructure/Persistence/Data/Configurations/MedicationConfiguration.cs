using Domain.Entities.MedicalModules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.Configurations
{
    public class MedicationConfiguration : IEntityTypeConfiguration<Medication>
    {
        public void Configure(EntityTypeBuilder<Medication> builder)
        {
            builder.Property(m => m.DosageForm).HasConversion(dos => dos.ToString(), dos => Enum.Parse<DosageForm>(dos));
            builder.HasMany(m => m.PrescriptionItems).WithOne(pi => pi.Medication).HasForeignKey(pr => pr.MedicationId);
        }
    }
}
