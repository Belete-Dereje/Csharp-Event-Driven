using MyApp.BusinessApi.DTOs;

namespace MyApp.BusinessApi.Services;

public partial class ProductService
{
    public Task<List<GetProductDto>> DeleteProduct(int id)
    {
        if (id > 0)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                return GetAllProducts();
            }
        }
        throw new InvalidOperationException("Product not found");
    }
}
