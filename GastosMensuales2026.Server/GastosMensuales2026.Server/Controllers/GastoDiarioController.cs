using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosMensuales2026.BD.Datos;
using GastosMensuales2026.BD.Datos.Entity;
using GastosMensuales2026.Repositorio;
using Microsoft.AspNetCore.Http.HttpResults;
using GastosMensuales2026.Shared.DTO;

namespace GastosMensuales2026.Server.Controllers
{
    [ApiController]
    [Route("api/GastoDiario")]
    public class GastoDiarioController : ControllerBase
    {
        private readonly IRepositorio<GastoDiario> repositorio;
        private readonly ISaldoService saldoService;

        public GastoDiarioController(IRepositorio<GastoDiario> repositorio, ISaldoService saldoService)
        {
            this.repositorio = repositorio;
            this.saldoService = saldoService;
        }

        [HttpGet]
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
                    UsuarioId = 1,
                    Fecha = DTO.Fecha,
                    Detalle = DTO.Detalle,
                    Categoria = DTO.Categoria,
                    Monto = DTO.Monto
                };
                var id = await repositorio.Insert(gastoDiario);

                // Actualizar saldo del usuario después de insertar gasto diario
                await saldoService.ActualizarSaldoUsuario(gastoDiario.UsuarioId);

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

                // Actualizar saldo del usuario después de modificar gasto diario
                await saldoService.ActualizarSaldoUsuario(DTO.UsuarioId);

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

                var usuarioId = gasto.UsuarioId;
                var resultado = await repositorio.Delete(id);

                if (!resultado)
                {
                    return NotFound($"No se pudo eliminar el registro con id {id}");
                }

                // Actualizar saldo del usuario después de eliminar gasto diario
                await saldoService.ActualizarSaldoUsuario(usuarioId);

                return Ok("El registro se eliminó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo eliminar el registro: {e.Message}");
            }
        }
    }
}