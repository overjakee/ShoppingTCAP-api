using ShoppingTCAP_api.DTOs.Product;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int productId);
    }
}
