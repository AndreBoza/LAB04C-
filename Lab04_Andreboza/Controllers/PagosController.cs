using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs;

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PagosController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/Pagos
        [HttpPost]
        public IActionResult CrearPago([FromBody] PagoDto pagoDto)
        {
            var pago = new Pago
            {
                OrdenId = pagoDto.OrdenId,
                Monto = pagoDto.Monto,
                FechaPago = pagoDto.FechaPago,
                MetodoPago = pagoDto.MetodoPago
            };

            _unitOfWork.Pagos.Add(pago);
            _unitOfWork.SaveChanges();

            return Ok("Pago registrado ✅");
        }

        // GET: api/Pagos
        [HttpGet]
        public IActionResult ObtenerPagos()
        {
            var pagos = _unitOfWork.Pagos.GetAll();
            var pagosDto = pagos.Select(p => new PagoDto
            {
                PagoId = p.PagoId,
                OrdenId = p.OrdenId,
                Monto = p.Monto,
                FechaPago = p.FechaPago,
                MetodoPago = p.MetodoPago
            });

            return Ok(pagosDto);
        }

        // GET: api/Pagos/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerPagoPorId(int id)
        {
            var pago = _unitOfWork.Pagos.GetById(id);
            if (pago == null)
                return NotFound("Pago no encontrado ❌");

            var pagoDto = new PagoDto
            {
                PagoId = pago.PagoId,
                OrdenId = pago.OrdenId,
                Monto = pago.Monto,
                FechaPago = pago.FechaPago,
                MetodoPago = pago.MetodoPago
            };

            return Ok(pagoDto);
        }

        // PUT: api/Pagos/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarPago(int id, [FromBody] PagoDto pagoDto)
        {
            if (pagoDto == null)
                return BadRequest("El pagoDto es requerido");

            var pagoExistente = _unitOfWork.Pagos.GetById(id);
            if (pagoExistente == null)
                return NotFound("Pago no encontrado ❌");

            pagoExistente.OrdenId = pagoDto.OrdenId;
            pagoExistente.Monto = pagoDto.Monto;
            pagoExistente.FechaPago = pagoDto.FechaPago;
            pagoExistente.MetodoPago = pagoDto.MetodoPago;

            _unitOfWork.Pagos.Update(pagoExistente);
            _unitOfWork.SaveChanges();

            return Ok("Pago actualizado 🔄");
        }

        // DELETE: api/Pagos/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarPago(int id)
        {
            var pago = _unitOfWork.Pagos.GetById(id);
            if (pago == null)
                return NotFound("Pago no encontrado ❌");

            _unitOfWork.Pagos.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Pago eliminado 🗑️");
        }
    }
}
