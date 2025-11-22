using ExpenseManager.Application.DTO.Maintenance;
using ExpenseManager.Application.Service.Maintenance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{
    /// <summary>
    /// Controller para gestionar los fondos monetarios con soporte OData
    /// </summary>
    public class MonetaryFundController : ODataController
    {
        private readonly MonetaryFundService _service;

        public MonetaryFundController(MonetaryFundService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los fondos monetarios con soporte OData (filter, select, orderby, etc.)
        /// </summary>
        [EnableQuery]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MonetaryFundDto>>> Get()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los fondos monetarios", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo fondo monetario
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UpdateCreateMonetaryFundDto>> Post([FromBody] UpdateCreateMonetaryFundDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(Get), new { key = result.MonetaryFundId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al crear el fondo monetario", message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza un fondo monetario existente
        /// </summary>
        [HttpPut]
        public async Task<ActionResult<UpdateCreateMonetaryFundDto>> Put([FromODataUri] int key, [FromBody] UpdateCreateMonetaryFundDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (key != dto.MonetaryFundId)
                {
                    return BadRequest(new { error = "El ID en la ruta no coincide con el ID en el cuerpo de la solicitud." });
                }

                var result = await _service.UpdateAsync(dto);

                if (result == null)
                {
                    return NotFound(new { error = $"MonetaryFund con ID {key} no encontrado." });
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Error de validación", message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al actualizar el fondo monetario", message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina (soft delete) un fondo monetario
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromODataUri] int key)
        {
            try
            {
                var result = await _service.DeleteAsync(key);

                if (!result)
                {
                    return NotFound(new { error = $"MonetaryFund con ID {key} no encontrado." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al eliminar el fondo monetario", message = ex.Message });
            }
        }
    }
}

