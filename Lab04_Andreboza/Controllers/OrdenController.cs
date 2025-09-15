using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs;
using System.Linq;

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdenController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrdenController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/Orden
        [HttpPost]
        public IActionResult CrearOrden([FromBody] OrdenDto ordenDto)
        {
            var orden = new Ordene
            {
                ClienteId = ordenDto.ClienteId,
                FechaOrden = ordenDto.FechaOrden ?? DateTime.Now,
                Total = ordenDto.Total
            };

            _unitOfWork.Ordenes.Add(orden);
            _unitOfWork.SaveChanges();

            return Ok("Orden creada con éxito ✅");
        }

        // GET: api/Orden
        [HttpGet]
        public IActionResult ObtenerOrdenes()
        {
            var ordenes = _unitOfWork.Ordenes.GetAll();

            var ordenesDto = ordenes.Select(o => new OrdenDto
            {
                OrdenId = o.OrdenId,
                ClienteId = o.ClienteId,
                FechaOrden = o.FechaOrden,
                Total = o.Total
            });

            return Ok(ordenesDto);
        }

        // GET: api/Orden/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerOrdenPorId(int id)
        {
            var orden = _unitOfWork.Ordenes.GetById(id);
            if (orden == null)
                return NotFound("Orden no encontrada ❌");

            var ordenDto = new OrdenDto
            {
                OrdenId = orden.OrdenId,
                ClienteId = orden.ClienteId,
                FechaOrden = orden.FechaOrden,
                Total = orden.Total
            };

            return Ok(ordenDto);
        }

        // PUT: api/Orden/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarOrden(int id, [FromBody] OrdenDto ordenDto)
        {
            var ordenExistente = _unitOfWork.Ordenes.GetById(id);
            if (ordenExistente == null)
                return NotFound("Orden no encontrada ❌");

            ordenExistente.ClienteId = ordenDto.ClienteId;
            ordenExistente.FechaOrden = ordenDto.FechaOrden ?? DateTime.Now;
            ordenExistente.Total = ordenDto.Total;

            _unitOfWork.Ordenes.Update(ordenExistente);
            _unitOfWork.SaveChanges();

            return Ok("Orden actualizada con éxito 🔄");
        }

        // DELETE: api/Orden/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarOrden(int id)
        {
            var orden = _unitOfWork.Ordenes.GetById(id);
            if (orden == null)
                return NotFound("Orden no encontrada ❌");

            _unitOfWork.Ordenes.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Orden eliminada con éxito 🗑️");
        }
    }
}
