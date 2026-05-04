using API_SCA.Models;
using API_SCA.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace API_SCA.Controllers
{
    [ApiController]
    [Route("api")]
    public class DestinatariosController : ControllerBase
    {
        private readonly SapQueryService _sapQueryService;
        private readonly FileLogger _logger;

        public DestinatariosController(SapQueryService sapQueryService, FileLogger logger)
        {
            _sapQueryService = sapQueryService;
            _logger = logger;
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new ApiResponseDto<object>
            {
                Ok = true,
                Message = "API SAP activa",
                Data = null
            });
        }

        [HttpGet("destinatarios")]
        public IActionResult ObtenerDestinatarios()
        {
            try
            {
                var data = _sapQueryService.ObtenerDestinatarios();

                return Ok(new ApiResponseDto<object>
                {
                    Ok = true,
                    Message = "Destinatarios obtenidos correctamente.",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error en /api/destinatarios", ex);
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