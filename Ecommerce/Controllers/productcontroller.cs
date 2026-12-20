using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    public class Productcontroller : Controller
    {
        // https:localhost/product/index
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Get_product_id(int id)
        {
            return View();

        }


    }
}
