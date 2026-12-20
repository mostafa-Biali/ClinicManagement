using Domain.Entities.PatientsModules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.OwnsOne(addr => addr.Address, addr => addr.WithOwner());
            builder.Property(gen => gen.Gender).HasConversion(gen => gen.ToString(), gen => Enum.Parse<Gender>(gen));
            builder.HasMany(p => p.Appointments).WithOne(a => a.Patient).HasForeignKey(a => a.PatientId);
            builder.HasMany(p => p.MedicalRecords).WithOne(m => m.Patient).HasForeignKey(m => m.PatientId);
        }
    }
}
