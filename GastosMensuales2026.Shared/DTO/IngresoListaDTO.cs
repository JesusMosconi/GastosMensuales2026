using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Shared.DTO
{
    public class IngresoListaDTO
    {
        public int Id { get; set; }
        public decimal Sueldo { get; set; } = 0;
        public decimal Sobrante { get; set; } = 0;
        public decimal Total { get; set; } = 0;
    }
}
