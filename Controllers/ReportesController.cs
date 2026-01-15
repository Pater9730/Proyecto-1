using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using P1.Services.Interfaces;

namespace P1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportesController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public ReportesController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet("Top5")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTop5()
        {
            var pedido = await _pedidoService.GetTopFive();
            return Ok(pedido);
        }

    }
}
