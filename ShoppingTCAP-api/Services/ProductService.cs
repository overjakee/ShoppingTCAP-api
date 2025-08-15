using ShoppingTCAP_api.DTOs.Product;
using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Interfaces.Services;
using ShoppingTCAP_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductResponse>> GetAllProductsAsync()
        {
            try
            {
                var result = await _productRepository.GetAllAsync();
                if (result == null || !result.Any())
                    return new List<ProductResponse>();

                var response = result.Select(p => new ProductResponse
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Price = p.Price,
                    StockQuantity = p.ProductStock?.Quantity ?? 0,
                    Unit = string.IsNullOrEmpty(p.Unit) ? "ชิ้น" : p.Unit
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving products", ex);
            }
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int productId)
        {
            try
            {
                var result = await _productRepository.GetByIdAsync(productId);
                if (result == null)
                    return null;

                var response = new ProductResponse
                {
                    ProductId = result.Id,
                    ProductName = result.Name,
                    Price = result.Price,
                    StockQuantity = result.ProductStock?.Quantity ?? 0,
                    Unit = string.IsNullOrEmpty(result.Unit) ? "ชิ้น" : result.Unit
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving product with ID {productId}", ex);
            }
        }
    }
}
