using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Interfaces.Services;
using ShoppingTCAP_api.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Services
{
    public class ProductStockService : IProductStockService
    {
        private readonly IProductStockRepository _productStockRepository;

        public ProductStockService(IProductStockRepository productStockRepository)
        {
            _productStockRepository = productStockRepository;
        }

        public async Task<List<ProductStock>> GetAllStocksAsync()
        {
            try
            {
                var stocks = await _productStockRepository.GetAllAsync();
                return stocks ?? new List<ProductStock>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving product stocks", ex);
            }
        }

        public async Task<ProductStock> GetStockByProductIdAsync(int productId)
        {
            try
            {
                var stock = await _productStockRepository.GetByProductIdAsync(productId);
                if (stock == null)
                    throw new KeyNotFoundException($"Stock for ProductId {productId} not found.");

                return stock;
            }
            catch (Exception ex) when (!(ex is KeyNotFoundException))
            {
                throw new Exception($"Error retrieving stock for ProductId {productId}", ex);
            }
        }
    }
}
