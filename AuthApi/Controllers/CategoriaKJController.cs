using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthApi.DTOs;
using AuthApi.Interfaces;
using AuthApi.Servicios;
using AuthApi.DTOs.UsuarioDTOs;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 protege todos los endpoints
    public class CategoriaRJController : ControllerBase
    {
        private readonly CategoriaKJService _service;

        // ✅ Constructor que inyecta el servicio
        public CategoriaRJController(CategoriaKJService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        // GET: api/CategoriaRJ
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaKJDto>>> GetAll()
        {
            var categorias = await _service.GetAllAsync();
            return Ok(categorias);
        }

        // GET: api/CategoriaRJ/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaKJDto>> GetById(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null) return NotFound();

            return Ok(categoria);
        }

        // POST: api/CategoriaRJ
        [HttpPost]
        public async Task<ActionResult<CategoriaKJDto>> Create(CategoriaKJCreateDto dto)
        {
            var nuevaCategoria = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = nuevaCategoria.Id }, nuevaCategoria);
        }

        // PUT: api/CategoriaRJ/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoriaKJCreateDto dto)
        {
            var actualizado = await _service.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();

            return NoContent();
        }

        // DELETE: api/CategoriaRJ/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.DeleteAsync(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}