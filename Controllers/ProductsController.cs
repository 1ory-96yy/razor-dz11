using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        var products = new List<Product>
        {
            new Product { Name = "Ноутбук", Price = 25000 },
            new Product { Name = "Мишка", Price = 800 }
        };

        ViewBag.Info = "Список актуальних товарів";
        return View(products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        return RedirectToAction("Index");
    }
}
