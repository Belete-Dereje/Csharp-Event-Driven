using MyApp.BusinessApi.DTOs;

namespace MyApp.BusinessApi.Interfaces;

public interface IProductService
{
    Task<List<GetProductDto>> AddProduct(CreateProductDto dto);
    Task<List<GetProductDto>> GetAll();
    Task<List<GetProductDto>> GetAllProducts();
    Task<List<GetProductDto>> UpdateProduct(int id, CreateProductDto dto);
    Task<List<GetProductDto>> DeleteProduct(int id);
}
