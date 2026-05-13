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
    [Route("api/Ingreso")]
    public class IngresoController : ControllerBase
    {
        private readonly IRepositorio<Ingreso> repositorio;
        private readonly ISaldoService saldoService;

        public IngresoController(IRepositorio<Ingreso> repositorio, ISaldoService saldoService)
        {
            this.repositorio = repositorio;
            this.saldoService = saldoService;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(IngresoDTO DTO)
        {
            try
            {
                var entidad = new Ingreso
                {
                    Sueldo = DTO.Sueldo,
                    Sobrante = DTO.Sobrante,
                    Total = DTO.Sueldo + DTO.Sobrante,
                    UsuarioId = DTO.UsuarioId
                };
                var id = await repositorio.Insert(entidad);

                // Actualizar saldo del usuario después de insertar ingreso
                await saldoService.ActualizarSaldoUsuario(entidad.UsuarioId);

                return Ok(entidad.Id);
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo insertar el registro: {e.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Ingreso>>> GetIngresos()
        {
            var ingreso = await repositorio.Select();
            if (ingreso == null)
            {
                return NotFound("No se encontraron resultados");
            }
            if (ingreso.Count == 0)
            {
                return NotFound("No existe este resultado por el momento");
            }
            return Ok(ingreso);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ingreso>> GetIngresoById(int id)
        {
            var ingreso = await repositorio.SelectById(id);
            if (ingreso == null)
            {
                return NotFound("No se encontraron resultados");
            }
            return Ok(ingreso);
        }

        [HttpGet("ListaIngresos")]
        public async Task<ActionResult<List<Ingreso>>> GetListaIngresos()
        {
            var ingreso = await repositorio.Select();
            var entidad = ingreso.Select(e => new IngresoListaDTO
            {
                Id = e.Id,
                Sueldo = e.Sueldo,
                Sobrante = e.Sobrante,
                Total = e.Total
            }).ToList();
            return Ok(entidad);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                // Obtener el ingreso antes de eliminarlo para saber el UsuarioId
                var ingreso = await repositorio.SelectById(id);
                if (ingreso == null)
                {
                    return NotFound($"No se encontró el registro con id {id}");
                }

                var usuarioId = ingreso.UsuarioId;
                var resultado = await repositorio.Delete(id);

                if (!resultado)
                {
                    return NotFound($"No se pudo eliminar el registro con id {id}");
                }

                // Actualizar saldo del usuario después de eliminar ingreso
                await saldoService.ActualizarSaldoUsuario(usuarioId);

                return Ok("El registro se eliminó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo eliminar el registro: {e.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Ingreso DTO)
        {
            try
            {
                var resultado = await repositorio.Update(id, DTO);
                if (!resultado)
                {
                    return NotFound($"No se encontró el registro con id {id}");
                }

                // Actualizar saldo del usuario después de modificar ingreso
                await saldoService.ActualizarSaldoUsuario(DTO.UsuarioId);

                return Ok("El registro se actualizó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo actualizar el registro: {e.Message}");
            }
        }
    }
}