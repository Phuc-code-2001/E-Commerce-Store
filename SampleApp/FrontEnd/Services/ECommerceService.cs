using FrontEnd.Data;
using System.Net.Http.Json;

namespace FrontEnd.Services;

public class ECommerceService
{
    private readonly HttpClient _httpClient;
    private const string API_BASE = "http://localhost:8080/api";

    public ECommerceService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Product methods
    public async Task<List<Product>> GetProductsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Product>>($"{API_BASE}/products") ?? [];
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Product>($"{API_BASE}/products/{id}");
    }

    // Order methods
    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Order>>($"{API_BASE}/orders") ?? [];
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Order>($"{API_BASE}/orders/{id}");
    }

    public async Task<Order?> CreateOrderAsync(Order order)
    {
        var response = await _httpClient.PostAsJsonAsync($"{API_BASE}/orders", order);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<Order>();
        }
        return null;
    }

    public async Task<Product?> UpdateProductStockAsync(int productId, int quantity)
    {
        var response = await _httpClient.PutAsJsonAsync<object?>($"{API_BASE}/products/{productId}/stock?quantity={quantity}", null);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<Product>();
        }
        return null;
    }
}
