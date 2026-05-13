using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class GastoDiarioListaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Detalle { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
    }
}
