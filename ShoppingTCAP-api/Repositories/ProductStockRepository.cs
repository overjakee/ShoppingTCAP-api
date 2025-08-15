using Microsoft.EntityFrameworkCore;
using ShoppingTCAP_api.Data;
using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Repositories
{
    public class ProductStockRepository : IProductStockRepository
    {
        private readonly ShoppingTCAPDbContext _context;
        public ProductStockRepository(ShoppingTCAPDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductStock>> GetAllAsync()
        {
            try
            {
                return await _context.ProductStocks
                                     .Include(ps => ps.Product)
                                     .AsNoTracking()
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving product stocks", ex);
            }
        }

        public async Task<ProductStock> GetByProductIdAsync(int productId)
        {
            try
            {
                var stock = await _context.ProductStocks
                                          .Include(ps => ps.Product)
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(ps => ps.ProductId == productId);

                if (stock == null)
                    throw new KeyNotFoundException($"Stock for ProductId {productId} not found.");

                return stock;
            }
            catch (Exception ex) when (!(ex is KeyNotFoundException))
            {
                throw new Exception($"Error retrieving stock for ProductId {productId}", ex);
            }
        }

        public async Task<ProductStock> UpdateAsync(ProductStock stock)
        {
            try
            {
                var existing = await _context.ProductStocks.FindAsync(stock.Id);
                if (existing == null)
                    throw new KeyNotFoundException($"Stock with ID {stock.Id} not found.");

                existing.Quantity = stock.Quantity;

                await _context.SaveChangesAsync();
                return existing;
            }
            catch (Exception ex) when (!(ex is KeyNotFoundException))
            {
                throw new Exception($"Error updating stock with ID {stock.Id}", ex);
            }
        }
    }
}
