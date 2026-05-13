using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosMensuales2026.Servicios.ServiciosHttp
{
    public class HttpRespuesta<T>
    {
        public HttpRespuesta(T? respuesta, bool error, HttpResponseMessage httpResponseMessage)
        {
            Respuesta = respuesta;
            Error = error;
            HttpResponseMessage = httpResponseMessage;
        }

        public T? Respuesta { get; }
        public bool Error { get; }
        public HttpResponseMessage HttpResponseMessage { get; set; }

        public string ObtenerError()
        {
            if (!Error) 
            {
                return string.Empty;
            }
            else
            {
                var statusCode = HttpResponseMessage.StatusCode;
                switch (statusCode) 
                {
                    case System.Net.HttpStatusCode.NotFound:
                        return "Recurso no encontrado.";
                    case System.Net.HttpStatusCode.Unauthorized:
                        return "No autorizado.";
                    case System.Net.HttpStatusCode.Forbidden:
                        return "Prohibido.";
                    case System.Net.HttpStatusCode.BadRequest:
                        return "No se pudo procesar la información.";
                    default:
                        return $"Error en la llamada HTTP. Código de estado: {statusCode}";
                }
            }
        }

    }

}
