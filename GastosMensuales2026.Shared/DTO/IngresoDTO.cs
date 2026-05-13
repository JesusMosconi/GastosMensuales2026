using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class IngresoDTO
    {
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Sueldo { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Sobrante { get; set; } = 0;

        [Required(ErrorMessage = ("No ingreso ningun valor"))]
        [Column(TypeName = "decimal(10, 2)")]
        public required decimal Total { get; set; } = 0;
        public required int UsuarioId { get; set; }
    }
}
