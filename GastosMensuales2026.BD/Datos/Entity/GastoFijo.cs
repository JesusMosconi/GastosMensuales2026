using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.BD.Datos.Entity
{
    public class GastoFijo : EntityBase
    {

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
  

        [Required(ErrorMessage ="Tiene que ingresar el Detalle del gasto")]
        [MaxLength(100)]
        public required string Detalle { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Monto { get; set; }


        public  bool Pagado { get; set; }

        public DateTime FechaPagado { get; set; }

    }
}
