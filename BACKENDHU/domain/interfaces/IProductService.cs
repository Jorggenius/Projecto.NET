using Domain.DTOs;

namespace Domain.Interfaces
{
    public interface IProductService
    {
        Task<(IEnumerable<ProductReadDto> items, int total)> GetPagedAsync(int page, int size);
        Task<ProductReadDto?> GetByIdAsync(int id);
        Task<ProductReadDto> CreateAsync(ProductCreateDto dto);
        Task<bool> UpdateAsync(int id, ProductUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
