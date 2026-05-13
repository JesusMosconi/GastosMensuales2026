
namespace GastosMensuales2026.Servicios.ServiciosHttp
{
    public interface IHttpServicio
    {
        Task<HttpRespuesta<T>> GetAsync<T>(string url);
        Task<HttpRespuesta<TResp>> PostAsync<T, TResp>(string url, T enviar);
    }
}