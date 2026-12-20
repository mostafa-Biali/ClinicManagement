using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Shared.Dtos;
namespace Service.Abstraction.Contract
{
    public interface IDataSignalService
    {
        //GetAllDataSignalAsync
        Task<IEnumerable<DataSignalDto>> GetAllDataSignalAsync();

    }
}
