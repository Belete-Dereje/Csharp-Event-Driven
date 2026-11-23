using MyApp.BusinessApi.DTOs;

namespace MyApp.BusinessApi.Services;

public partial class ProductService
{
    public Task<List<GetProductDto>> UpdateProduct(int id, CreateProductDto dto)
    {
        if (id > 0 && dto != null)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Name = dto.Name;
                product.Price = dto.Price;
                product.Quantity = dto.Quantity;
                _context.SaveChanges();
                return GetAllProducts();
            }
        }
        throw new InvalidOperationException("Product not found");
    }
}
