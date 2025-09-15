using Microsoft.AspNetCore.Mvc;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;
using Lab04_Andreboza.DTOs;

namespace Lab04_Andreboza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoriaController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // POST: api/Categoria
        [HttpPost]
        public IActionResult CrearCategoria([FromBody] CategoriaDto categoriaDto)
        {
            var categoria = new Categoria
            {
                Nombre = categoriaDto.Nombre
            };

            _unitOfWork.Categorias.Add(categoria);
            _unitOfWork.SaveChanges();

            return Ok("Categoría creada con éxito ✅");
        }

        // GET: api/Categoria
        [HttpGet]
        public IActionResult ObtenerCategorias()
        {
            var categorias = _unitOfWork.Categorias.GetAll();

            var categoriasDto = categorias.Select(c => new CategoriaDto
            {
                CategoriaId = c.CategoriaId,
                Nombre = c.Nombre
            });

            return Ok(categoriasDto);
        }

        // GET: api/Categoria/{id}
        [HttpGet("{id}")]
        public IActionResult ObtenerCategoriaPorId(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return NotFound("Categoría no encontrada ❌");

            var categoriaDto = new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = categoria.Nombre
            };

            return Ok(categoriaDto);
        }

        // PUT: api/Categoria/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarCategoria(int id, [FromBody] CategoriaDto categoriaDto)
        {
            var categoriaExistente = _unitOfWork.Categorias.GetById(id);
            if (categoriaExistente == null)
                return NotFound("Categoría no encontrada ❌");

            categoriaExistente.Nombre = categoriaDto.Nombre;

            _unitOfWork.Categorias.Update(categoriaExistente);
            _unitOfWork.SaveChanges();

            return Ok("Categoría actualizada con éxito 🔄");
        }

        // DELETE: api/Categoria/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarCategoria(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return NotFound("Categoría no encontrada ❌");

            _unitOfWork.Categorias.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Categoría eliminada con éxito 🗑️");
        }
    }
}
