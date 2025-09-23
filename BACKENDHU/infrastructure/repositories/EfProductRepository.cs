using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EfProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public EfProductRepository(AppDbContext db) => _db = db;

        public async Task<(IEnumerable<Product> items, int total)> GetPagedAsync(int page, int size)
        {
            page = Math.Max(1, page);
            size = size < 1 ? 10 : size;

            var query = _db.Products.AsNoTracking().OrderBy(p => p.Id);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        public Task<Product?> GetByIdAsync(int id) =>
            _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public async Task<Product> AddAsync(Product entity)
        {
            _db.Products.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(Product entity)
        {
            var exists = await _db.Products.AnyAsync(p => p.Id == entity.Id);
            if (!exists) return false;

            _db.Products.Update(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Products.FindAsync(id);
            if (entity is null) return false;

            _db.Products.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public Task<bool> ExistsAsync(int id) =>
            _db.Products.AnyAsync(p => p.Id == id);

        // Con SQL Server (IDENTITY) no necesitamos NextIdAsync, pero la interfaz lo pide:
        public Task<int> NextIdAsync() => Task.FromResult(0);
    }
}
