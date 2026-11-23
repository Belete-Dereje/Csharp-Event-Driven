using Microsoft.AspNetCore.Mvc;
using MyApp.BusinessApi.DTOs;
using MyApp.BusinessApi.Interfaces;

namespace MyApp.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost("AddProduct")]
    public async Task<List<GetProductDto>> AddProduct([FromBody] CreateProductDto dto)
        => await _productService.AddProduct(dto);

    [HttpGet("GetAllProducts")]
    public async Task<List<GetProductDto>> GetAllProducts()
        => await _productService.GetAllProducts();

    [HttpPut("UpdateProduct/{id}")]
    public async Task<List<GetProductDto>> UpdateProduct(int id, [FromBody] CreateProductDto dto)
        => await _productService.UpdateProduct(id, dto);

    [HttpDelete("DeleteProduct/{id}")]
    public async Task<List<GetProductDto>> DeleteProduct(int id)
        => await _productService.DeleteProduct(id);
}