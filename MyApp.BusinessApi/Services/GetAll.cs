using Microsoft.EntityFrameworkCore;
using MyApp.BusinessApi.DTOs;

namespace MyApp.BusinessApi.Services;

public partial class ProductService
{
    public async Task<List<GetProductDto>> GetAllProducts()
    {
        var products = await _context.Products.ToListAsync();
        foreach (var p in products)
        {
            GetProductDto dto = new GetProductDto();
            dto.Id = p.Id;
            dto.Name = p.Name;
            dto.Price = p.Price;
            dto.Quantity = p.Quantity;
            productDtos.Add(dto);
        }
        return productDtos;
    }

    public Task<List<GetProductDto>> GetAll()
    {
        return GetAllProducts();
    }
}
