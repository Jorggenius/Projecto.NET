using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<(IEnumerable<Product> items, int total)> GetPagedAsync(int page, int size);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> AddAsync(Product entity);
        Task<bool> UpdateAsync(Product entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> NextIdAsync();
    }
}
