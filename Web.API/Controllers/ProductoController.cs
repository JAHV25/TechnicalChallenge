using Application.Services.Productos;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.API.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductService _productoService;

        public ProductoController(IProductService productoService)
        {
            _productoService = productoService;
        }

        [HttpPost("cargar-inventario")]
        public async Task<IActionResult> CargarInventario(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                return BadRequest(new { mensaje = "Por favor, sube un archivo válido." });
            }

            var extension = Path.GetExtension(archivo.FileName).ToLower();
            if (extension != ".xlsx")
            {
                return BadRequest(new { mensaje = "Solo se permiten archivos Excel (.xlsx)." });
            }

            try
            {
                using (var stream = archivo.OpenReadStream())
                {
                    var reporte = await _productoService.SubirExcel(stream);

                    return Ok(reporte);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno al procesar el archivo.", detalle = ex.Message });
            }
        }
    }
}
