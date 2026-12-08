using Microsoft.AspNetCore.Mvc;
using Practica3_API.Models;

namespace Practica3_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ErrorController : ControllerBase
    {
        [Route("CapturarError")]
        public IActionResult CapturarError()
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new ResponseApi { Mensaje = "Se presentó un inconveniente técnico" });
        }
    }
}
