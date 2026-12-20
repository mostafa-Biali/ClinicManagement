using Domain.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Contract
{
    public interface IDataSignalCollector
    {
        List<(DataSignal Signal, object Entity)> EntityEntries(IEnumerable<EntityEntry> entityEntries);
    }
}
