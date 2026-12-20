using Microsoft.AspNetCore.Mvc;
using Service.Abstraction.Contract;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{
    public class DataSignalController(IServiceManager _serviceManager) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataSignalDto>>> GetAllDataSignalAsync()
            => Ok(await _serviceManager.dataSignalService.GetAllDataSignalAsync());
    }
}
