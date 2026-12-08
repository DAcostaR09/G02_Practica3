using Microsoft.AspNetCore.Mvc;

namespace Practica3_WEB.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult CapturarError()
        {
            return View("Error");
        }
    }
}
