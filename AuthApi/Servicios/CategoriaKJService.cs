using AuthApi.DTOs;
using AuthApi.Entidades;
using AuthApi.Interfaces;
using AuthApi.Repositorios;

namespace AuthApi.Servicios
{
    public class CategoriaKJService
    {
        private readonly ICategoriaKJRepository _repository;

        public CategoriaKJService(ICategoriaKJRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CategoriaKJDto>> GetAllAsync()
        {
            var categorias = await _repository.GetAllAsync();
            return categorias.Select(c => new CategoriaKJDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion
            });
        }

        public async Task<CategoriaKJDto?> GetByIdAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria == null) return null;

            return new CategoriaKJDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task<CategoriaKJDto> AddAsync(CategoriaKJCreateDto dto)
        {
            var categoria = new CategoriaKJ
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _repository.AddAsync(categoria);
            await _repository.SaveChangesAsync();

            return new CategoriaKJDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task<bool> UpdateAsync(int id, CategoriaKJCreateDto dto)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria == null) return false;

            categoria.Nombre = dto.Nombre;
            categoria.Descripcion = dto.Descripcion;

            await _repository.UpdateAsync(categoria);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
            return await _repository.SaveChangesAsync();
        }
    }
}
