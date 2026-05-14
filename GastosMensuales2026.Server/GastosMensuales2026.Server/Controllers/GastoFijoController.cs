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
    [Route("api/GastoFijo")]
    public class GastoFijoController : ControllerBase
    {
        private readonly IRepositorio<GastoFijo> repositorio;

        public GastoFijoController(IRepositorio<GastoFijo> repositorio)
        {
            this.repositorio = repositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<GastoFijo>>> GetGastosFijos()
        {
            var gastoFijo = await repositorio.Select();
            if (gastoFijo == null)
            {
                return NotFound("No se encontraron resultados");
            }
            if (gastoFijo.Count == 0)
            {
                return NotFound("No existe este resultado por el momento");
            }
            return Ok(gastoFijo);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GastoFijo>> GetGastoFijoById(int id)
        {
            var gastoFijo = await repositorio.SelectById(id);
            if (gastoFijo == null)
            {
                return NotFound("No se encontraron resultados");
            }
            return Ok(gastoFijo);
        }

        [HttpGet("ListaGastosFijos")]
        public async Task<ActionResult<List<GastoFijo>>> GetListaGastosFijos()
        {
            var gastoFijo = await repositorio.Select();
            var entidad = gastoFijo.Select(e => new GastoFijoListaDTO
            {
                Id = e.Id,
                Detalle = e.Detalle,
                Monto = e.Monto,
                Pagado = e.Pagado,
                FechaPagado = e.FechaPagado
            }).ToList();
            return Ok(entidad);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(GastoFijoDTO DTO)
        {
            try
            {
                var entidad = new GastoFijo
                {
                    Detalle = DTO.detalle,
                    Monto = DTO.monto,
                    Pagado = DTO.pagado,
                    FechaPagado = DTO.fechaPagado
                };
                var id = await repositorio.Insert(entidad);



                return Ok(entidad.Id);
            }
            catch (Exception e)
            {
                return BadRequest($"No se pudo insertar el registro: {e.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, GastoFijo DTO)
        {
            try
            {
                // Obtener el estado anterior para comparar
                var gastoAnterior = await repositorio.SelectById(id);
                if (gastoAnterior == null)
                {
                    return NotFound("No se encontró el registro");
                }

                bool estabaImpago = !gastoAnterior.Pagado;
                bool ahoraPagado = DTO.Pagado;

                var resultado = await repositorio.Update(id, DTO);
                if (!resultado)
                {
                    return NotFound("No se pudo actualizar el registro");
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
                // Obtener el gasto antes de eliminarlo
                var gasto = await repositorio.SelectById(id);
                if (gasto == null)
                {
                    return NotFound($"No se encontró el registro con id {id}");
                }

                bool estabaPagado = gasto.Pagado;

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