using Microsoft.EntityFrameworkCore;
using ShoppingTCAP_api.Data;
using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Models;

namespace ShoppingTCAP_api.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ShoppingTCAPDbContext _context;
        public CartRepository(ShoppingTCAPDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetAllAsync()
        {
            try
            {
                return await _context.CartItems
                                     .Include(ci => ci.Product)
                                     .AsNoTracking()
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting all cart items", ex);
            }
        }

        public async Task<CartItem?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.CartItems
                                     .Include(ci => ci.Product)
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(ci => ci.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting cart item with id {id}", ex);
            }
        }

        public async Task<CartItem> AddAsync(CartItem item)
        {
            try
            {
                if (item.Product != null)
                {
                    _context.Entry(item.Product).State = EntityState.Unchanged;
                }

                _context.CartItems.Add(item);
                await _context.SaveChangesAsync();

                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding cart item", ex);
            }
        }

        public async Task<bool> UpdateAsync(CartItem item)
        {
            try
            {
                var existing = await _context.CartItems.FindAsync(item.Id);
                if (existing == null) return false;

                existing.Quantity = item.Quantity;
                existing.ProductId = item.ProductId;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating cart item with id {item.Id}", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var item = await _context.CartItems.FindAsync(id);
                if (item == null) return false;

                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting cart item with id {id}", ex);
            }
        }

        public async Task<bool> ClearCartAsync()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM CartItems");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error clearing cart", ex);
            }
        }
    }
}
