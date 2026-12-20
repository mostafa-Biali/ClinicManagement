using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Data.Configurations
{
    public class DataSignalConfiguration : IEntityTypeConfiguration<DataSignal>
    {
        public void Configure(EntityTypeBuilder<DataSignal> builder)
        {
            builder.Property(d => d.EntityType).IsRequired().HasMaxLength(50);
            builder.Property(d => d.PropertyName).IsRequired().HasMaxLength(50);
            builder.Property(d => d.CreatedAt).IsRequired();
            builder.Property(d => d.OldValue).HasMaxLength(500);
            builder.Property(d => d.NewValue).HasMaxLength(500);
        }
    }
}
