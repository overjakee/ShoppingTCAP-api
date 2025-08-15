using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Services
{
    public interface IProductStockService
    {
        Task<List<ProductStock>> GetAllStocksAsync();
        Task<ProductStock> GetStockByProductIdAsync(int productId);
    }
}
