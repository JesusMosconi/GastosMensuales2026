using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class GastoFijoListaDTO
    {
        public int Id { get; set; }
        public string Detalle { get; set; } = string.Empty;
        public decimal Monto { get; set; } = 0;
        public bool Pagado { get; set; } = false;
        public DateTime FechaPagado { get; set; } = DateTime.Now;
    }
}
