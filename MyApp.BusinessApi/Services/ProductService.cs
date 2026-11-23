using MyApp.BusinessApi.DTOs;
using MyApp.BusinessApi.Interfaces;
using MyApp.Data.Context;

namespace MyApp.BusinessApi.Services;

public partial class ProductService : IProductService
{
    private readonly AppDbContext _context;
    List<GetProductDto> productDtos = new List<GetProductDto>();

    public ProductService(AppDbContext context)
    {
        _context = context;
    }
}
