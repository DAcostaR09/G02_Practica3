using System.ComponentModel.DataAnnotations;

namespace Practica3_WEB.Models
{
    public class AbonoRequestModel
    {
        [Required(ErrorMessage = "La compra es obligatoria")]
        public int? IdCompra { get; set; }

        [Required(ErrorMessage = "El abono es obligatorio")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El abono debe ser mayor que cero")]
        public decimal? Monto { get; set; }
    }
}
