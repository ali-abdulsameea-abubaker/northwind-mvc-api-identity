using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using NorthwindMVC.Models;

namespace NorthwindMVC.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7089/api/";

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Method to fetch all products
        public async Task<List<Product>> GetProductsAsync()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}Products");
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                return new List<Product>();
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API Response: {json}"); // Log the JSON response
            return JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Method to fetch products by category
        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}Products/ByCategory/{categoryId}");
            if (!response.IsSuccessStatusCode) return new List<Product>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Method to fetch categories
        public async Task<List<Category>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}categories");

            // Log the status code for debugging
            Console.WriteLine($"Response Status Code: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                // Log the response content if the request fails
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error Response: {errorContent}");
                return new List<Category>();
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Category>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Method to fetch all products
        // Method to fetch categories
        public async Task<Product> GetProductAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}Products/{id}");

            // Log the status code for debugging
            Console.WriteLine($"Response Status Code: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                // Log the response content if the request fails
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error Response: {errorContent}");
                return null; // Return null if the product is not found or an error occurs
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Product>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
