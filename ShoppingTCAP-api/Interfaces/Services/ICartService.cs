using ShoppingTCAP_api.DTOs.Cart;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Interfaces.Services
{
    public interface ICartService
    {
        Task<List<GetCartResponse>> GetCartItemsAsync();
        Task<AddCartResponse> AddToCartAsync(AddCartRequest item);
        Task<UpdateCartResponse> UpdateCartItemAsync(int id, UpdateCartRequest item);
        Task<RemoveFromCartResponse> RemoveFromCartAsync(int id);
        Task<ClearCartResponse> ClearCartAsync();
        Task<CheckoutResponse> CheckoutAsync();
    }
}
