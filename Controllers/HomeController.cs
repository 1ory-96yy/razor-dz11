using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "??????? ??????? ?? ???????!";
        ViewBag.Number = 123;
        return View();
    }

    public IActionResult About()
    {
        return View();
    }
}
