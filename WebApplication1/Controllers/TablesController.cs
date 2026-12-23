using Microsoft.AspNetCore.Mvc;
using BBL;
using model;

namespace api_restaurant_admin.Controllers
{
    public class TablesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
