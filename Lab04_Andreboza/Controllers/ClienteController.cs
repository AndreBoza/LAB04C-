using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs;

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/Cliente
        [HttpPost]
        public IActionResult CrearCliente([FromBody] ClienteDto clienteDto)
        {
            if (clienteDto == null || string.IsNullOrWhiteSpace(clienteDto.Nombre) || string.IsNullOrWhiteSpace(clienteDto.Correo))
                return BadRequest("Los datos del cliente no son válidos ❌");

            var cliente = new Cliente
            {
                Nombre = clienteDto.Nombre,
                Correo = clienteDto.Correo,
                FechaCreacion = DateTime.Now
            };

            _unitOfWork.Clientes.Add(cliente);
            _unitOfWork.SaveChanges();

            var clienteCreado = new ClienteDto
            {
                ClienteId = cliente.ClienteId,
                Nombre = cliente.Nombre,
                Correo = cliente.Correo
            };

            return CreatedAtAction(nameof(ObtenerClientePorId), new { id = cliente.ClienteId }, clienteCreado);
        }

        // GET: api/Cliente
        [HttpGet]
        public IActionResult ObtenerClientes()
        {
            var clientes = _unitOfWork.Clientes.GetAll()
                .Select(c => new ClienteDto
                {
                    ClienteId = c.ClienteId,
                    Nombre = c.Nombre,
                    Correo = c.Correo
                });

            return Ok(clientes);
        }

        // GET: api/Cliente/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerClientePorId(int id)
        {
            var cliente = _unitOfWork.Clientes.GetById(id);
            if (cliente == null)
                return NotFound("Cliente no encontrado ❌");

            var clienteDto = new ClienteDto
            {
                ClienteId = cliente.ClienteId,
                Nombre = cliente.Nombre,
                Correo = cliente.Correo
            };

            return Ok(clienteDto);
        }

        // PUT: api/Cliente/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarCliente(int id, [FromBody] ClienteDto clienteDto)
        {
            if (clienteDto == null || string.IsNullOrWhiteSpace(clienteDto.Nombre) || string.IsNullOrWhiteSpace(clienteDto.Correo))
                return BadRequest("Los datos del cliente no son válidos ❌");

            var clienteExistente = _unitOfWork.Clientes.GetById(id);
            if (clienteExistente == null)
                return NotFound("Cliente no encontrado ❌");

            clienteExistente.Nombre = clienteDto.Nombre;
            clienteExistente.Correo = clienteDto.Correo;

            _unitOfWork.Clientes.Update(clienteExistente);
            _unitOfWork.SaveChanges();

            var clienteActualizado = new ClienteDto
            {
                ClienteId = clienteExistente.ClienteId,
                Nombre = clienteExistente.Nombre,
                Correo = clienteExistente.Correo
            };

            return Ok(clienteActualizado);
        }

        // DELETE: api/Cliente/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarCliente(int id)
        {
            var cliente = _unitOfWork.Clientes.GetById(id);
            if (cliente == null)
                return NotFound("Cliente no encontrado ❌");

            _unitOfWork.Clientes.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok($"Cliente con ID {id} eliminado con éxito 🗑️");
        }
    }
}
