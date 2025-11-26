using ApiProductos.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelosCompartidos;


namespace ApiProductos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ContextoInventario _contexto;

        public ProductosController(ContextoInventario contexto)
        {
            _contexto = contexto;
        }

        //GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> ObtenerProductos()
        {
            return await _contexto.Productos.ToListAsync();
        }

        // GET: aspi/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> ObtenerProducto(int id)
        {
            var producto = await _contexto.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound("Producto No Encontrado.");
            }

            return producto;
        }

        // POST: api/Productos
        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto(Producto producto)
        {
            _contexto.Productos.Add(producto);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerProductos), new { id = producto.Id }, producto);
        }

        // PUT: api/Productos/ajustar-stock/5
        // ESTE ES EL ENDPOINT CRÍTICO PARA LA COMUNICACIÓN ENTRE MICROSERVICIOS
        [HttpPut("ajustar-stock/{id}")]
        public async Task<ActionResult> AjustarStock(int id, [FromBody] int cantidadAjuste)
        {
            var producto = await _contexto.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound("Producto no encontrado para ajustar stock.");
            }

            // Actualizamos el stock
            producto.Stock += cantidadAjuste;

            // Validamos que no quede negativo.
            if (producto.Stock < 0)
            {
                return BadRequest($"Stock Insuficiente. Stoch Actual: {producto.Stock - cantidadAjuste}");
            }

            await _contexto.SaveChangesAsync();

            return Ok(new{ Mensaje= "Stock Actualizado", NuevoStock = producto.Stock - cantidadAjuste });
        }
    }
}
