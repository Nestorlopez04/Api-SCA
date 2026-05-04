using API_SCA.Models;
using API_SCA.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace API_SCA.Controllers
{
    [ApiController]
    [Route("api")]
    public class OfertasController : ControllerBase
    {
        private readonly SapQueryService _sapQueryService;
        private readonly FileLogger _logger;

        public OfertasController(SapQueryService sapQueryService, FileLogger logger)
        {
            _sapQueryService = sapQueryService;
            _logger = logger;
        }

        [HttpGet("ofertas_pedidos")]
        public IActionResult ObtenerOfertasConPedido()
        {
            try
            {
                var data = _sapQueryService.ObtenerOfertasConPedido();

                return Ok(new ApiResponseDto<object>
                {
                    Ok = true,
                    Message = "Ofertas con pedido obtenidas correctamente.",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error en /api/ofertas-con-pedido", ex);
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
