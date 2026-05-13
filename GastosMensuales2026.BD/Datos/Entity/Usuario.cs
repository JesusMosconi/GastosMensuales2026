using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.BD.Datos.Entity
{
    public class Usuario : EntityBase
    {

        [Required(ErrorMessage = "Debe ingresar su nombre")]
        [MaxLength(45, ErrorMessage = "Demasiados Caracteres")]
        public required string Nombre { get; set; }
        [Required(ErrorMessage = "Debe ingresar su apellido")]
        [MaxLength(45, ErrorMessage = "Demasiados Caracteres")]
        public required string Apellido { get; set; }
        [Required(ErrorMessage = "Debe ingresar su saldo inicial")]
        [Column(TypeName = "decimal(10, 2)")]
        public required decimal Saldo { get; set; } = 0;
    }
}