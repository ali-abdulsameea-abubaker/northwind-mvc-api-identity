using Microsoft.AspNetCore.Mvc;
using NorthwindMVC.Models;
using NorthwindMVC.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NorthwindMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApiService _apiService;


        public ProductsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
       
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Fetch categories and pass them to the view
            var categories = await _apiService.GetCategoriesAsync();
            ViewBag.Categories = categories;

            List<Product> products;

            // Fetch all products if no category filter is applied
            if (!categoryId.HasValue)
            {
                products = await _apiService.GetProductsAsync();
            }
            else
            {
                // Fetch products by category if a category is selected
                products = await _apiService.GetProductsByCategoryAsync(categoryId.Value);
            }

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                // Fetch the product by ID using the new method
                var product = await _apiService.GetProductAsync(id);

                // If the product is not found, return a user-friendly error message
                if (product == null)
                {
                    ViewBag.ErrorMessage = $"Product with ID {id} not found.";
                    return View("Error");
                }

                // Fetch categories and pass the category name to the view
                var categories = await _apiService.GetCategoriesAsync();
                var category = categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                ViewBag.CategoryName = category?.CategoryName;

                return View(product);
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                Console.WriteLine($"Error: {ex.Message}");

                // Return a generic error message
                ViewBag.ErrorMessage = "An error occurred while processing your request.";
                return View("Error");
            }
        }



    }
}