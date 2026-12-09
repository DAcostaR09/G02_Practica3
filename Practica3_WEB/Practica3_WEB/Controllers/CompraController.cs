using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        [HttpGet]
        public IActionResult Registro()
        {
            CargarComprasPendientes();
            return View(new AbonoRequestModel());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Registro(AbonoRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarComprasPendientes();
                return View(model);
            }

            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Compra/RegistrarAbono";

            var response = _httpClient.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
                return RedirectToAction("Consulta", "Compra");

            ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;
            CargarComprasPendientes();
            return View(model);
        }

        [HttpGet]
        public IActionResult ConsultarSaldoCompra(int id)
        {
            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Compra/ConsultarSaldoCompra?id=" + id;

            var response = client.GetAsync(url).Result;

            if (response.StatusCode != HttpStatusCode.OK)
                return StatusCode((int)response.StatusCode);

            var json = response.Content.ReadAsStringAsync().Result;
            return Content(json, "application/json");
        }

        private void CargarComprasPendientes()
        {
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Compra/ConsultarCompras";

            var response = _httpClient.GetAsync(url).Result;
            var compras = new List<CompraResponseModel>();

            if (response.StatusCode == HttpStatusCode.OK)
                compras = response.Content.ReadFromJsonAsync<List<CompraResponseModel>>().Result ?? [];
            else if (ViewBag.Mensaje == null)
                ViewBag.Mensaje = response.Content.ReadFromJsonAsync<ResponseApi>().Result?.Mensaje;

            ViewBag.Compras = compras
                .Where(c => c.Estado == "Pendiente")
                .Select(c => new SelectListItem { Value = c.IdCompra.ToString(), Text = c.Descripcion })
                .ToList();
        }
    }
}