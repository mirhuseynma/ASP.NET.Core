using Microsoft.AspNetCore.Mvc;

namespace TestAplication.WebTester.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int id)
        {
            var products = new List<Models.Products>
            {
                new Models.Products { Id = 1, Name = "Product 1", Description = "Description of Product 1", Price = 10.99m },
                new Models.Products { Id = 2, Name = "Product 2", Description = "Description of Product 2", Price = 19.99m },
                new Models.Products { Id = 3, Name = "Product 3", Description = "Description of Product 3", Price = 5.99m }
            };
                
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return Json(product);
        }
    }
}
