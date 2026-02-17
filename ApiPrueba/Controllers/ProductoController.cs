using ApiPrueba.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace ApiPrueba.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
       
        private static List<Producto> _db = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Teclado Mecánico", Precio = 10.99m },
            new Producto { Id = 2, Nombre = "Coche barato", Precio = 20.50m },
            new Producto { Id = 3, Nombre = "Monitor", Precio = 15.75m }
        };

        [HttpGet]
        public IActionResult Get([FromQuery] string? buscar)
        {
            var resultado = _db.AsQueryable();
            if (!String.IsNullOrEmpty(buscar))
            {
                resultado = resultado.Where(p => p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(resultado.ToList());
        }

        [HttpPost]
        public ActionResult Post([FromBody] Producto nuevo)
        {
            nuevo.Id = _db.Count > 0 ? _db.Max(x => x.Id) + 1 : 1;
            _db.Add(nuevo);
            return CreatedAtAction(nameof(Get), new {id = nuevo.Id }, nuevo);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var prod = _db.FirstOrDefault(p => p.Id == id);

            if (prod == null)
            {
                return NotFound();
            }

            _db.Remove(prod);

            return NoContent();
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Producto productoEditado)
        {
            var productoExistente = _db.FirstOrDefault(p => p.Id == id);
            if (productoExistente == null) return NotFound();

            productoExistente.Nombre = productoEditado.Nombre;
            productoExistente.Precio = productoEditado.Precio;
            productoExistente.Categoria = productoEditado.Categoria;

            return Ok(productoExistente);
        }
    }
}
