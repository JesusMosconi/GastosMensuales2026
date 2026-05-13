using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class GastoFijoDTO
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Tiene que ingresar el Detalle del gasto")]
        [MaxLength(100)]
        public required string detalle { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal monto { get; set; } = 0;
        public bool pagado { get; set; } = false;
        public DateTime fechaPagado { get; set; } = DateTime.Now;

    }
}
