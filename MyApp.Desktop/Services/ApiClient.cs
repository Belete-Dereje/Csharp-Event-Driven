
using System.Net.Http.Json;
using MyApp.Desktop.DTOs;

namespace MyApp.Desktop.Services;

internal class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient()
    {
        _httpClient = new HttpClient();

        _httpClient.BaseAddress = new Uri("https://localhost:7100");
    }

    public async Task<AuthResponseDto?> Register(RegisterDto request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Users/register", request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AuthResponseDto>();
    }
    public async Task<List<GetProductDto>?> AddProduct(CreateProductDto request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Products/AddProduct", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GetProductDto>>();
    }

    public async Task<List<GetProductDto>?> GetAllProducts()
    {
        var response = await _httpClient.GetAsync(
            "api/Products/GetAllProducts");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GetProductDto>>();
    }

    public async Task<List<GetProductDto>?> UpdateProduct(int id, CreateProductDto request)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/Products/UpdateProduct/{id}", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GetProductDto>>();
    }

    public async Task<List<GetProductDto>?> DeleteProduct(int id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/Products/DeleteProduct/{id}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<GetProductDto>>();
    }
}
