using Microsoft.EntityFrameworkCore;
using ShoppingTCAP_api.Data;
using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ShoppingTCAPDbContext _context;
        public ProductRepository(ShoppingTCAPDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            try
            {
                return await _context.Products
                                     .Include(p => p.ProductStock)
                                     .AsNoTracking()
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                // log exception ถ้ามีระบบ logging
                throw new Exception("Error retrieving products", ex);
            }
        }

        public async Task<Product> GetByIdAsync(int productId)
        {
            try
            {
                var result = await _context.Products
                                           .Include(p => p.ProductStock)
                                           .AsNoTracking()
                                           .FirstOrDefaultAsync(p => p.Id == productId);
                if (result == null)
                {
                    throw new KeyNotFoundException($"Product with ID {productId} not found.");
                }

                return result;
            }
            catch (Exception ex) when (!(ex is KeyNotFoundException))
            {
                throw new Exception($"Error retrieving product with ID {productId}", ex);
            }
        }
    }
}
