using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Repositories
{
    public interface ICartRepository
    {
            Task<List<CartItem>> GetAllAsync();
            Task<CartItem> GetByIdAsync(int id);
            Task<CartItem> AddAsync(CartItem item);
            Task<bool> UpdateAsync(CartItem item);
            Task<bool> DeleteAsync(int id);
            Task<bool> ClearCartAsync();
    }
}
