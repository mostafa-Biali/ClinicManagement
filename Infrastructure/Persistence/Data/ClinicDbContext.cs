using Domain.Entities;
using Domain.Entities.DoctorModules;
using Domain.Entities.MedicalModules;
using Domain.Entities.PatientsModules;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction.Contract;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Persistence.Data
{
    public class ClinicDbContext : DbContext
    {
        private readonly IDataSignalCollector _dataSignalCollector;
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options , IDataSignalCollector dataSignalCollector) : base(options)
        {
            _dataSignalCollector = dataSignalCollector;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly);
        }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var listDataSignals = _dataSignalCollector.EntityEntries(
                ChangeTracker.Entries()
                );
            await using var Begintransaction = await Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var resultOne = await base.SaveChangesAsync(cancellationToken);

                if (listDataSignals.Count == 0)
                {
                    await Begintransaction.CommitAsync(cancellationToken);
                    return resultOne;
                }
                foreach (var listinDataSignal in listDataSignals)
                {
                    var entity = (BaseEntity<int>)listinDataSignal.Entity;
                    listinDataSignal.Signal.EntityId = entity.Id;
                    Set<DataSignal>().Add(listinDataSignal.Signal);

                }

                var resultTwo = await base.SaveChangesAsync(cancellationToken) + resultOne;
                await Begintransaction.CommitAsync(cancellationToken);
                return resultTwo;
            }
            catch
            {
                await Begintransaction.RollbackAsync(CancellationToken.None);
                throw;
            }

        }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DataSignal> DataSignals { get; set; }
    }
}
