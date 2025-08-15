using ShoppingTCAP_api.DTOs.Product;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Services
{
    public interface IProductService
    {
        Task<List<ProductResponse>> GetAllProductsAsync();
        Task<ProductResponse?> GetProductByIdAsync(int id);
    }
}
