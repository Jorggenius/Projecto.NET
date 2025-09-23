using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<(IEnumerable<ProductReadDto> items, int total)> GetPagedAsync(int page, int size)
        {
            var (items, total) = await _repo.GetPagedAsync(page, size);
            var dtos = items.Select(p => new ProductReadDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Active));
            return (dtos, total);
        }

        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            return p is null ? null : new ProductReadDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Active);
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            var entity = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                Active = true
            };
            var saved = await _repo.AddAsync(entity);
            return new ProductReadDto(saved.Id, saved.Name, saved.Description, saved.Price, saved.Stock, saved.Active);
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
        {
            if (!await _repo.ExistsAsync(id)) return false;

            var entity = new Product
            {
                Id = id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                Active = dto.Active
            };

            return await _repo.UpdateAsync(entity);
        }

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
