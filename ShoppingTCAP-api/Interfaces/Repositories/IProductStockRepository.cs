using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Repositories
{
    public interface IProductStockRepository
    {
        Task<List<ProductStock>> GetAllAsync();
        Task<ProductStock> GetByProductIdAsync(int productId);
        Task<ProductStock> UpdateAsync(ProductStock stock);
    }
}
