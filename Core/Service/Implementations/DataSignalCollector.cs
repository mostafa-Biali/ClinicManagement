using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Service.Abstraction.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class DataSignalCollector : IDataSignalCollector
    {
        public List<(DataSignal Signal, object Entity)> EntityEntries(IEnumerable<EntityEntry> entityEntries)
        {

            var entities = entityEntries
               .Where(e =>
               (e.State == EntityState.Added
               || e.State == EntityState.Modified
               || e.State == EntityState.Deleted)
               && e.Entity is not DataSignal && e.Entity is BaseEntity<int>);
            List<(DataSignal Signal, object Entity)> listDataSignals = new();
            foreach (var entry in entities)
            {
                var entityName = entry.Metadata.ClrType.Name;

                var PropertiesName = entry.Properties;
                foreach (var Property in PropertiesName)
                {
                    var Name = Property.Metadata.Name;

                    {
                        var oldValue = Property.OriginalValue?.ToString();
                        var newValue = Property.CurrentValue?.ToString();
                        switch (entry.State)
                        {
                            case EntityState.Added:
                                oldValue = null;
                                break;
                            case EntityState.Modified:
                                if (!Property.IsModified)
                                    continue;
                                break;
                            case EntityState.Deleted:
                                newValue = null;
                                break;

                        }
                        var dataSignal = new DataSignal()
                        {
                            EntityType = entityName,

                            PropertyName = Name,

                            OldValue = oldValue,
                            NewValue = newValue,


                        };
                        listDataSignals.Add((dataSignal, entry.Entity));
                    }
                }

            }
            return listDataSignals;
        }
    }
}
