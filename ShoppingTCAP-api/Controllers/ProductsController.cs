using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingTCAP_api.DTOs.Product;
using ShoppingTCAP_api.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var result = await _productService.GetAllProductsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult> GetById(int productId)
        {
            try
            {
                var result = await _productService.GetProductByIdAsync(productId);
                if (result == null)
                    return NotFound($"Product with ID {productId} not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
