using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosMensuales2026.BD.Datos;
using GastosMensuales2026.BD.Datos.Entity;
using GastosMensuales2026.Repositorio;
using Microsoft.AspNetCore.Http.HttpResults;
using GastosMensuales2026.Shared.DTO;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Authorization;

namespace GastosMensuales2026.Server.Controllers
{
    [ApiController]
    [Route("api/GastoDiario")]
    public class GastoDiarioController : ControllerBase
    {
        private readonly IRepositorio<GastoDiario> repositorio;
        private readonly IOutputCacheStore outputCacheStore;

        private const string CacheKey = "GastoDiarioCache";

        public GastoDiarioController(IRepositorio<GastoDiario> repositorio, IOutputCacheStore outputCacheStore)
        {
            this.repositorio = repositorio;
            this.outputCacheStore = outputCacheStore;
        }

        [HttpGet]
        [AllowAnonymous]
        [OutputCache(Tags = new[] {CacheKey})]
        public async Task<ActionResult<List<GastoDiarioListaDTO>>> GetGastosDiarios()
        {
            var gastoDiario = await repositorio.Select();
            if (gastoDiario == null)
            {
                return NotFound("No se encontraron resultados");
            }
            if (gastoDiario.Count == 0)
            {
                return NotFound("No existe este resultado por el momento");
            }

            Response.Headers["Cache-Control"] = "public, max-age=30"; // Cachear la respuesta por 30 segundos
            return Ok(gastoDiario);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GastoDiario>> GetGastoDiarioById(int id)
        {
            var gastoDiario = await repositorio.SelectById(id);
            if (gastoDiario == null)
            {
                return NotFound("No se encontraron resultados");
            }
            return Ok(gastoDiario);
        }

        [HttpGet("ListaGastosDiarios")]
        public async Task<ActionResult<List<GastoDiario>>> GetListaGastosDiarios()
        {
            var gastoDiario = await repositorio.Select();
            var entidad = gastoDiario.Select(e => new GastoDiarioListaDTO
            {
                Id = e.Id,
                Fecha = e.Fecha,
                Monto = e.Monto,
                Detalle = e.Detalle,
            }).ToList();
            return Ok(entidad);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(GastoDiarioDTO DTO)
        {
            try
            {
                GastoDiario gastoDiario = new GastoDiario
                {
                    Fecha = DTO.Fecha,
                    Detalle = DTO.Detalle,
                    Categoria = DTO.Categoria,
                    Monto = DTO.Monto
                };
                var id = await repositorio.Insert(gastoDiario);


                return Ok(gastoDiario.Id);
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo insertar el registro: {e.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, GastoDiario DTO)
        {
            try
            {
                var resultado = await repositorio.Update(id, DTO);
                if (!resultado)
                {
                    return NotFound($"No se encontró el registro con id {id}");
                }


                return Ok("El registro se actualizó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo actualizar el registro: {e.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                // Obtener el gasto antes de eliminarlo para saber el UsuarioId
                var gasto = await repositorio.SelectById(id);
                if (gasto == null)
                {
                    return NotFound($"No se encontró el registro con id {id}");
                }

                var resultado = await repositorio.Delete(id);

                if (!resultado)
                {
                    return NotFound($"No se pudo eliminar el registro con id {id}");
                }

                return Ok("El registro se eliminó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo eliminar el registro: {e.Message}");
            }
        }
    }
}