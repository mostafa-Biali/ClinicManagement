using AutoMapper;
using Domain.Contract;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Service.Abstraction.Contract;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Implementations
{
    public class DataSignalService(IUnitOfWork _unitOfWork , IMapper _mapper) : IDataSignalService
    {
        public async Task<IEnumerable<DataSignalDto>> GetAllDataSignalAsync()
        {
            var dataSignals = await _unitOfWork.GetRepository<DataSignal, long>().GetAllAsync();
            return _mapper.Map<IEnumerable<DataSignalDto>>(dataSignals);
        }
    }
}
