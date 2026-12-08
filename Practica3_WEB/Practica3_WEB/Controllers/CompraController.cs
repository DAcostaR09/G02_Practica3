using Microsoft.AspNetCore.Mvc;
using Practica3_WEB.Models;
using System.Net;

namespace Practica3_WEB.Controllers
{
    public class CompraController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        [HttpGet]
        public IActionResult Consulta()
        {
            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Compra/ConsultarCompras";

            var response = client.GetAsync(url).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;
                return View(new List<CompraResponseModel>());
            }

            var datos = response.Content.ReadFromJsonAsync<List<CompraResponseModel>>().Result;
            return View(datos);
        }
    }
}
