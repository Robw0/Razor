using Microsoft.AspNetCore.Mvc;
using Razor.Models;

namespace Razor.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult ProductList()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 999.99M, InStock = true },
                new Product { Id = 2, Name = "Headphones", Price = 149.99M, InStock = false },
                new Product { Id = 3, Name = "Mouse", Price = 49.99M, InStock = true }
            };

            ViewBag.ProductCount = products.Count;
            return View(products);
        }
    }
}