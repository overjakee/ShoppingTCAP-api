using Microsoft.EntityFrameworkCore;
using ShoppingTCAP_api.Data;
using ShoppingTCAP_api.DTOs.Cart;
using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Interfaces.Services;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartItemRepository;
        private readonly IProductStockRepository _productStockRepository;
        private readonly ShoppingTCAPDbContext _context;

        public CartService(ICartRepository cartItemRepository, IProductStockRepository productStockRepository, ShoppingTCAPDbContext context)
        {
            _cartItemRepository = cartItemRepository;
            _productStockRepository = productStockRepository;
            _context = context;
        }

        public async Task<List<GetCartResponse>> GetCartItemsAsync()
        {
            var result = await _cartItemRepository.GetAllAsync();
            if (result == null || !result.Any())
                return new List<GetCartResponse>();

            var response = result.Select(item => new GetCartResponse
            {
                id = item.Id,
                productId = item.ProductId,
                quantity = item.Quantity,
                price = item.Price,
                productName = item.Product.Name,
                unit = item.Product.Unit
            }).ToList();

            return response;
        }

        public async Task<AddCartResponse> AddToCartAsync(AddCartRequest item)
        {
            var productStock = await _productStockRepository.GetByProductIdAsync(item.ProductId);
            if (productStock == null)
                throw new KeyNotFoundException("สินค้าไม่พบในสต็อก");

            if (productStock.Quantity < item.Quantity)
                throw new InvalidOperationException("Stock ไม่เพียงพอ");

            var addItem = new CartItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = productStock.Product.Price
            };

            var result = await _cartItemRepository.AddAsync(addItem);
            if (result == null)
                throw new Exception("ไม่สามารถเพิ่มสินค้าลงตะกร้าได้");

            return new AddCartResponse
            {
                isSuccess = true,
                cartId = result.Id
            };
        }

        public async Task<UpdateCartResponse> UpdateCartItemAsync(int id, UpdateCartRequest item)
        {
            var stock = await _productStockRepository.GetByProductIdAsync(item.ProductId);
            if (stock == null)
                throw new KeyNotFoundException("สินค้าไม่พบในสต็อก");

            if (stock.Quantity < item.Quantity)
                throw new InvalidOperationException("Stock ไม่เพียงพอ");

            var getCartItem = await _cartItemRepository.GetByIdAsync(id);
            if (getCartItem == null)
                throw new KeyNotFoundException("ไม่เจอในตะกร้าสินค้า");

            getCartItem.Quantity = item.Quantity;

            var result = await _cartItemRepository.UpdateAsync(getCartItem);
            return new UpdateCartResponse
            {
                isSuccess = result
            };
        }

        public async Task<RemoveFromCartResponse> RemoveFromCartAsync(int id)
        {
            var cartItem = await _cartItemRepository.GetByIdAsync(id);
            if (cartItem == null)
                throw new KeyNotFoundException("ไม่เจอในตะกร้าสินค้า");

            var result = await _cartItemRepository.DeleteAsync(id);
            return new RemoveFromCartResponse
            {
                isSuccess = result
            };
        }

        public async Task<ClearCartResponse> ClearCartAsync()
        {
            var result = await _cartItemRepository.ClearCartAsync();
            return new ClearCartResponse
            {
                isSuccess = result
            };
        }

        public async Task<CheckoutResponse> CheckoutAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cartItems = await _cartItemRepository.GetAllAsync();
                if (cartItems == null || !cartItems.Any())
                    throw new InvalidOperationException("ไม่มีสินค้าที่จะ checkout");

                decimal total = 0;

                foreach (var item in cartItems)
                {
                    var stock = await _productStockRepository.GetByProductIdAsync(item.ProductId);
                    if (stock == null || stock.Quantity < item.Quantity)
                        throw new InvalidOperationException($"Stock ไม่เพียงพอสำหรับสินค้า {item.Product.Name}");

                    stock.Quantity -= item.Quantity;
                    if (stock.Quantity == 0)
                        stock.Status = "OutOfStock";

                    await _productStockRepository.UpdateAsync(stock);

                    total += item.Quantity * item.Price;
                }

                await _cartItemRepository.ClearCartAsync();
                await transaction.CommitAsync();

                return new CheckoutResponse
                {
                    IsSuccess = true,
                    TotalAmount = total
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
