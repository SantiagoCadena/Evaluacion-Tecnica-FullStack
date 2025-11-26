using ApiTransacciones.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelosCompartidos;
using System.Text.Json; // Necesario para leer la respuesta del otro microservicio

namespace ApiTransacciones.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesController : ControllerBase
    {
        private readonly ContextoTransacciones _contexto;
        private readonly IHttpClientFactory _httpClientFactory; // La fábrica de teléfonos

        // Inyectamos el contexto (BD) y el Factory (HTTP)
        public TransaccionesController(ContextoTransacciones contexto, IHttpClientFactory httpClientFactory)
        {
            _contexto = contexto;
            _httpClientFactory = httpClientFactory;
        }

        // POST: api/transacciones/registrar
        [HttpPost("registrar")]
        public async Task<IActionResult> RegistrarTransaccion([FromBody] Transaccion transaccion)
        {
            // 1. Validar datos básicos
            if (transaccion.Cantidad <= 0) return BadRequest("Cantidad incorrecta");

            // 2. Preparar la llamada al Microservicio de Productos
            var cliente = _httpClientFactory.CreateClient("ClienteProductos");

            // 3. VERIFICAR STOCK (Comunicación Síncrona)
            // Llamamos a GET /api/productos/{id}
            var respuesta = await cliente.GetAsync($"api/productos/{transaccion.ProductoId}");

            if (!respuesta.IsSuccessStatusCode) return BadRequest("Producto no encontrado");

            var contenido = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var producto = JsonSerializer.Deserialize<Producto>(contenido, opciones);

            // 4. Validar si hay stock suficiente (Solo si es Venta)
            if (transaccion.Tipo == "VENTA" && producto.Stock < transaccion.Cantidad)
            {
                return BadRequest($"Stock insuficiente. Quedan {producto.Stock}");
            }

            // 5. Guardar Transacción Localmente
            transaccion.Fecha = DateTime.Now;
            transaccion.PrecioTotal = transaccion.Cantidad * transaccion.PrecioUnitario;

            _contexto.Transacciones.Add(transaccion);
            await _contexto.SaveChangesAsync();

            // 6. ACTUALIZAR STOCK EN EL OTRO LADO
            int ajuste = (transaccion.Tipo == "VENTA") ? -transaccion.Cantidad : transaccion.Cantidad;

            // Llamamos a PUT /api/productos/ajustar-stock/{id}
            var respuestaAjuste = await cliente.PutAsJsonAsync(
                $"api/productos/ajustar-stock/{transaccion.ProductoId}",
                ajuste
            );

            if (!respuestaAjuste.IsSuccessStatusCode) return StatusCode(500, "Error actualizando stock");

            return Ok(transaccion);
        }

        // GET: api/transacciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaccion>>> Listar()
        {
            return await _contexto.Transacciones.ToListAsync();
        }
    }
}