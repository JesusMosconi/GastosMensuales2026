using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class GastoDiarioDTO
    {
        public int UsuarioId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe aclarar el detalle")]
        [MaxLength(100, ErrorMessage = "Ha excedido el limite de caracteres")]
        public required string Detalle { get; set; } = "";

        [Required(ErrorMessage = "Debe aclarar a que categoria pertenece")]
        public required string Categoria { get; set; } = "";

        [Required(ErrorMessage = "Debe ingresar el monto")]
        [Column(TypeName = "decimal(10, 2)")]
        public required decimal Monto { get; set; } = 0;



    }
}
