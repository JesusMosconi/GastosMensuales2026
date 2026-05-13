
namespace GastosMensuales2026.Repositorio
{
    public interface ISaldoService
    {
        Task ActualizarSaldoUsuario(int usuarioId);
        Task<decimal> CalcularSaldoUsuario(int usuarioId);
    }
}