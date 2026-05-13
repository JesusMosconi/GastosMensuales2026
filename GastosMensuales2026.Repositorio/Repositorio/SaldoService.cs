using GastosMensuales2026.BD.Datos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GastosMensuales2026.Repositorio
{
    public class SaldoService : ISaldoService
    {
        private readonly MiDBcontext _context;

        public SaldoService(MiDBcontext context)
        {
            _context = context;
        }

        public async Task<decimal> CalcularSaldoUsuario(int usuarioId)
        {
            // Calcular total de ingresos
            var totalIngresos = await _context.Ingresos
                .Where(i => i.UsuarioId == usuarioId)
                .SumAsync(i => (decimal?)i.Total) ?? 0;

            // Calcular total de gastos fijos PAGADOS
            var totalGastosFijosPagados = await _context.GastosFijos
                .Where(g => g.UsuarioId == usuarioId && g.Pagado)
                .SumAsync(g => (decimal?)g.Monto) ?? 0;

            // Calcular total de gastos diarios
            var totalGastosDiarios = await _context.GastosDiarios
                .Where(g => g.UsuarioId == usuarioId)
                .SumAsync(g => (decimal?)g.Monto) ?? 0;

            // Fórmula: Saldo = Total_Ingresos - Total_Gastos_Fijos_Pagados - Total_Gastos_Diarios
            var saldoCalculado = totalIngresos - totalGastosFijosPagados - totalGastosDiarios;

            return saldoCalculado;
        }

        public async Task ActualizarSaldoUsuario(int usuarioId)
        {
            // Verificar que el usuario existe
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
            {
                throw new Exception($"No se encontró el usuario con ID {usuarioId}");
            }

            // Calcular el nuevo saldo
            var nuevoSaldo = await CalcularSaldoUsuario(usuarioId);

            // Actualizar el saldo del usuario
            usuario.Saldo = nuevoSaldo;

            // Guardar los cambios
            await _context.SaveChangesAsync();
        }
    }
}
