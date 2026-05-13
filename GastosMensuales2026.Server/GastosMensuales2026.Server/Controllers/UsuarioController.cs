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
    [Route("api/Usuario")]
    public class UsuarioController : ControllerBase
    {
        private readonly IRepositorio<Usuario> repositorio;
        private readonly ISaldoService saldoService;

        public UsuarioController(IRepositorio<Usuario> repositorio, ISaldoService saldoService)
        {
            this.repositorio = repositorio;
            this.saldoService = saldoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuarioListaDTO>>> GetUsuarios()
        {
            var usuario = await repositorio.Select();
            if (usuario == null)
            {
                return NotFound("No se encontraron resultados");
            }
            if (usuario.Count == 0)
            {
                return NotFound("No existe este resultado por el momento");
            }
            return Ok(usuario);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UsuarioListaDTO>> GetUsuarioById(int id)
        {
            var usuario = await repositorio.SelectById(id);
            if (usuario == null)
            {
                return NotFound("No se encontraron resultados");
            }
            return Ok(usuario);
        }

        [HttpGet("ListaUsuarios")]
        public async Task<ActionResult<List<Usuario>>> GetListaUsuarios()
        {
            var usuario = await repositorio.Select();
            var entidad = usuario.Select(e => new UsuarioListaDTO
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Saldo = e.Saldo
            }).ToList();
            return Ok(entidad);
        }

        // Nuevo endpoint para obtener el saldo actualizado de un usuario
        [HttpGet("{id:int}/saldo")]
        public async Task<ActionResult<decimal>> GetSaldoUsuario(int id)
        {
            try
            {
                var usuario = await repositorio.SelectById(id);
                if (usuario == null)
                {
                    return NotFound($"No se encontró el usuario con id {id}");
                }

                var saldo = await saldoService.CalcularSaldoUsuario(id);
                return Ok(saldo);
            }
            catch (Exception e)
            {
                return BadRequest($"Error al calcular el saldo: {e.Message}");
            }
        }

        // Nuevo endpoint para recalcular y actualizar el saldo de un usuario
        [HttpPost("{id:int}/actualizar-saldo")]
        public async Task<ActionResult> ActualizarSaldoUsuario(int id)
        {
            try
            {
                var usuario = await repositorio.SelectById(id);
                if (usuario == null)
                {
                    return NotFound($"No se encontró el usuario con id {id}");
                }

                await saldoService.ActualizarSaldoUsuario(id);
                return Ok("El saldo se actualizó correctamente");
            }
            catch (Exception e)
            {
                return BadRequest($"Error al actualizar el saldo: {e.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(UsuarioDTO DTO)
        {
            try
            {
                Usuario usuario = new Usuario()
                {
                    Nombre = DTO.Nombre,
                    Apellido = DTO.Apellido,
                    Saldo = 0 // Inicializar en 0, se calculará automáticamente
                };
                var id = await repositorio.Insert(usuario);
                return Ok(usuario.Id);
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo insertar el registro: {e.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Usuario DTO)
        {
            var resultado = await repositorio.Update(id, DTO);
            if (!resultado)
            {
                return BadRequest("No se pudo actualizar el registro");
            }
            return Ok($"El registro con el id: {id}, se ha actualizado correctamente!");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var resultado = await repositorio.Delete(id);
            if (!resultado)
            {
                return NotFound("No se pudo eliminar el registro");
            }
            return Ok($"El registro con el id: {id}, se ha eliminado correctamente!");
        }
    }
}