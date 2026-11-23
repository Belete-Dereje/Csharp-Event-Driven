using MyApp.BusinessApi.DTOs;
using MyApp.Data.Entities;

namespace MyApp.BusinessApi.Services;

public partial class ProductService
{
    public async Task<List<GetProductDto>> AddProduct(CreateProductDto dto)
    {
        if (dto != null)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity
            };
            _context.Products.Add(product);
            _context.SaveChanges();
            return await GetAllProducts();
        }
        else
        {
            return productDtos;
        }
    }
}
