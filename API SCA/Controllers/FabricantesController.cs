using API_SCA.Models;
using API_SCA.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace API_SCA.Controllers
{
    [ApiController]
    [Route("api/fabricantes")]
    public class FabricantesController : ControllerBase
    {
        private readonly SapQueryService _sapQueryService;

        public FabricantesController(SapQueryService sapQueryService)
        {
            _sapQueryService = sapQueryService;
        }

        [HttpGet]
        public IActionResult ObtenerFabricantes()
        {
            try
            {
                List<FabricanteArticuloDto> data = _sapQueryService.ObtenerFabricantesArticulos();
                return Ok(new ApiResponseDto<List<FabricanteArticuloDto>>
                {
                    Ok = true,
                    Message = "OK",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponseDto<object>
                {
                    Ok = false,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
    }
}