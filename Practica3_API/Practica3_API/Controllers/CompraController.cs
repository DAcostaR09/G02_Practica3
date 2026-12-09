using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Practica3_API.Models;

namespace Practica3_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController(IConfiguration _configuration) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarCompras")]
        public IActionResult ConsultarCompras()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var response = context.Query<CompraResponseModel>("sp_ConsultarCompras");

            if (!response.Any())
                return NotFound(new ResponseApi { Mensaje = "No hay compras registradas en este momento" });

            return Ok(response);
        }

        [HttpGet]
        [Route("ConsultarSaldoCompra")]
        public IActionResult ConsultarSaldoCompra(int id)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdCompra", id);

            var response = context.QueryFirstOrDefault<CompraResponseModel>("sp_ConsultarSaldoCompra", parameters);

            if (response == null)
                return NotFound(new ResponseApi { Mensaje = "No se encontró la compra indicada" });

            return Ok(response);
        }

        [HttpPost]
        [Route("RegistrarAbono")]
        public IActionResult RegistrarAbono(AbonoRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("Variables:ConnectionString"));

            var parameters = new DynamicParameters();
            parameters.Add("@IdCompra", model.IdCompra);
            parameters.Add("@Monto", model.Monto);

            var response = context.QuerySingle<int>("sp_RegistrarAbono", parameters);

            if (response <= 0)
                return UnprocessableEntity(new ResponseApi { Mensaje = "No se registró el abono. Verifique que no supere el saldo de la compra" });

            return Ok(new ResponseApi { Mensaje = "Se registró el abono correctamente" });
        }
    }
}