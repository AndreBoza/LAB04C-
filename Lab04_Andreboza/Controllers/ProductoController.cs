using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs;

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductoController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/Producto
        [HttpPost]
        public IActionResult CrearProducto([FromBody] ProductoDto productoDto)
        {
            var producto = new Producto
            {
                Nombre = productoDto.Nombre,
                Descripcion = productoDto.Descripcion,
                Precio = productoDto.Precio,
                Stock = productoDto.Stock,
                CategoriaId = productoDto.CategoriaId
            };

            _unitOfWork.Productos.Add(producto);
            _unitOfWork.SaveChanges();

            return Ok("✅ Producto creado con éxito");
        }

        // GET: api/Producto
        [HttpGet]
        public IActionResult ObtenerProductos()
        {
            var productos = _unitOfWork.Productos.GetAll();

            var productosDto = productos.Select(p => new ProductoDto
            {
                ProductoId = p.ProductoId,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                CategoriaId = p.CategoriaId
            });

            return Ok(productosDto);
        }

        // GET: api/Producto/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerProductoPorId(int id)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return NotFound("❌ Producto no encontrado");

            var productoDto = new ProductoDto
            {
                ProductoId = producto.ProductoId,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock,
                CategoriaId = producto.CategoriaId
            };

            return Ok(productoDto);
        }

        // PUT: api/Producto/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarProducto(int id, [FromBody] ProductoDto productoDto)
        {
            var productoExistente = _unitOfWork.Productos.GetById(id);
            if (productoExistente == null)
                return NotFound("❌ Producto no encontrado");

            productoExistente.Nombre = productoDto.Nombre;
            productoExistente.Descripcion = productoDto.Descripcion;
            productoExistente.Precio = productoDto.Precio;
            productoExistente.Stock = productoDto.Stock;
            productoExistente.CategoriaId = productoDto.CategoriaId;

            _unitOfWork.Productos.Update(productoExistente);
            _unitOfWork.SaveChanges();

            return Ok("🔄 Producto actualizado con éxito");
        }

        // DELETE: api/Producto/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return NotFound("❌ Producto no encontrado");

            _unitOfWork.Productos.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("🗑️ Producto eliminado con éxito");
        }
    }
}
