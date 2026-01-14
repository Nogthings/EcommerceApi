using EcommerceApi.Models;

namespace EcommerceApi.Repositories
{
    public interface IProductRepository
    {
        IQueryable<Product> GetAllQuery();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);

        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}