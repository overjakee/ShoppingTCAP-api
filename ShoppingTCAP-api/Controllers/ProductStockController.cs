using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingTCAP_api.Interfaces.Services;
using ShoppingTCAP_api.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingTCAP_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductStockController : ControllerBase
    {
        private readonly IProductStockService _stockService;

        public ProductStockController(IProductStockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var result = await _stockService.GetAllStocksAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult> GetByProductId(int productId)
        {
            try
            {
                var result = await _stockService.GetStockByProductIdAsync(productId);
                if (result == null)
                    return NotFound($"Stock for ProductId {productId} not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
