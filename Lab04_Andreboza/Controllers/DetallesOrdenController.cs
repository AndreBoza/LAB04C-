using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs; // Asegúrate de tener el DTO

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetallesOrdenController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DetallesOrdenController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/DetallesOrden
        [HttpPost]
        public IActionResult CrearDetalle([FromBody] DetallesOrdenDto detalleDto)
        {
            var detalle = new Detallesorden
            {
                OrdenId = detalleDto.OrdenId,
                ProductoId = detalleDto.ProductoId,
                Cantidad = detalleDto.Cantidad,
                Precio = detalleDto.Precio
            };

            _unitOfWork.DetallesOrden.Add(detalle);
            _unitOfWork.SaveChanges();

            return Ok("Detalle de orden creado ✅");
        }

        // GET: api/DetallesOrden
        [HttpGet]
        public IActionResult ObtenerDetalles()
        {
            var detalles = _unitOfWork.DetallesOrden.GetAll();
            var detallesDto = detalles.Select(d => new DetallesOrdenDto
            {
                DetalleId = d.DetalleId,
                OrdenId = d.OrdenId,
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                Precio = d.Precio
            });

            return Ok(detallesDto);
        }

        // GET: api/DetallesOrden/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerDetallePorId(int id)
        {
            var detalle = _unitOfWork.DetallesOrden.GetById(id);
            if (detalle == null)
                return NotFound("Detalle no encontrado ❌");

            var detalleDto = new DetallesOrdenDto
            {
                DetalleId = detalle.DetalleId,
                OrdenId = detalle.OrdenId,
                ProductoId = detalle.ProductoId,
                Cantidad = detalle.Cantidad,
                Precio = detalle.Precio
            };

            return Ok(detalleDto);
        }

        // PUT: api/DetallesOrden/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarDetalle(int id, [FromBody] DetallesOrdenDto detalleDto)
        {
            if (detalleDto == null)
                return BadRequest("El detalleDto es requerido");

            var detalleExistente = _unitOfWork.DetallesOrden.GetById(id);
            if (detalleExistente == null)
                return NotFound("Detalle no encontrado ❌");

            detalleExistente.OrdenId = detalleDto.OrdenId;
            detalleExistente.ProductoId = detalleDto.ProductoId;
            detalleExistente.Cantidad = detalleDto.Cantidad;
            detalleExistente.Precio = detalleDto.Precio;

            _unitOfWork.DetallesOrden.Update(detalleExistente);
            _unitOfWork.SaveChanges();

            return Ok("Detalle actualizado con éxito 🔄");
        }
        
        // DELETE: api/DetallesOrden/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarDetalle(int id)
        {
            var detalle = _unitOfWork.DetallesOrden.GetById(id);
            if (detalle == null)
                return NotFound("Detalle no encontrado ❌");

            _unitOfWork.DetallesOrden.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Detalle de orden eliminado 🗑️");
        }
    }
}
