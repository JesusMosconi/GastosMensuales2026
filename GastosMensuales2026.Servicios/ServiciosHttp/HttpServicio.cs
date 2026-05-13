using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GastosMensuales2026.Servicios.ServiciosHttp
{
    public class HttpServicio : IHttpServicio
    {
        private readonly HttpClient http;

        public HttpServicio(HttpClient http)
        {
            this.http = http;
        }
        public async Task<HttpRespuesta<T>> GetAsync<T>(string url)
        {
            var httpResponse = await http.GetAsync(url);
            if (httpResponse.IsSuccessStatusCode)
            {
                var respuesta = await desSerializar<T>(httpResponse);
                return new HttpRespuesta<T>(respuesta, false, httpResponse);
            }
            else
            {
                return new HttpRespuesta<T>(default, true, httpResponse);
            }

        }
        public async Task<HttpRespuesta<TResp>> PostAsync<T, TResp>(string url, T enviar)
        {
            var enviarJson = JsonSerializer.Serialize(enviar);
            var enviarContent = new StringContent(enviarJson, Encoding.UTF8, "application/json");
            var httpResponse = await http.PostAsync(url, enviarContent);
            if (httpResponse.IsSuccessStatusCode)
            {
                var respuesta = await desSerializar<TResp>(httpResponse);
                return new HttpRespuesta<TResp>(respuesta, false, httpResponse);
            }
            else
            {
                return new HttpRespuesta<TResp>(default, true, httpResponse);
            }
        }

        private async Task<T?> desSerializar<T>(HttpResponseMessage httpResponse)
        {
            var RespStr = await httpResponse.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(RespStr,
               new JsonSerializerOptions
               {
                   PropertyNameCaseInsensitive = true
               });
        }
    }
}
