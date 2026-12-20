using Domain.Entities.DoctorModules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
          builder.HasOne(d => d.Department).WithMany(d => d.Doctors).HasForeignKey(d => d.DepartmentId);
          builder.HasMany(d => d.Appointments).WithOne(a => a.Doctor).HasForeignKey(a => a.DoctorId);
          builder.HasMany(d => d.MedicalRecords).WithOne(a => a.Doctor).HasForeignKey(m => m.DoctorId);
        }
    }
}
