using lr8_ASP.Models;
using Microsoft.AspNetCore.Mvc;

namespace lr8_ASP.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult ShowProduct()
        {
            List<Product> products = // list for products to display in view
            [
                new Product
                {
                    Id = 1,
                    Name = "Apple",
                    Price = 10,
                    CreatedDate = new DateTime(2026, 1, 10)
                },

                new Product
                {
                    Id = 2,
                    Name = "Lemon",
                    Price = 15,
                    CreatedDate = new DateTime(2026, 3, 20)
                },

                new Product
                {
                    Id=3,
                    Name = "Banana",
                    Price = 30,
                    CreatedDate = new DateTime(2026, 4, 5)

                }

            ];

            return View(products);
        }
    }
}
