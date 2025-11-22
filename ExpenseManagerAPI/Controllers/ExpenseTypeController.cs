using ExpenseManager.Application.DTO.Maintenance;
using ExpenseManager.Application.Service.Maintenance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{

    public class ExpenseTypeController : ODataController
    {
        private readonly ExpenseTypeService _service;

        public ExpenseTypeController(ExpenseTypeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los tipos de gastos con soporte OData (filter, select, orderby, etc.)
        /// </summary>
        [EnableQuery]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseTypeDto>>> Get()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los tipos de gastos", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo tipo de gasto
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UpdateCreateExpenseTypeDto>> Post([FromBody] UpdateCreateExpenseTypeDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(Get), new { key = result.ExpenseTypeId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al crear el tipo de gasto", message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza un tipo de gasto existente
        /// </summary>
        [HttpPut]
        public async Task<ActionResult<UpdateCreateExpenseTypeDto>> Put([FromODataUri] int key, [FromBody] UpdateCreateExpenseTypeDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (key != dto.ExpenseTypeId)
                {
                    return BadRequest(new { error = "El ID en la ruta no coincide con el ID en el cuerpo de la solicitud." });
                }

                var result = await _service.UpdateAsync(dto);

                if (result == null)
                {
                    return NotFound(new { error = $"Tipo de gasto con ID {key} no encontrado." });
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Error de validación", message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al actualizar el tipo de gasto", message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina (soft delete) un tipo de gasto
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromODataUri] int key)
        {
            try
            {
                var result = await _service.DeleteAsync(key);

                if (!result)
                {
                    return NotFound(new { error = $"Tipo de gasto con ID {key} no encontrado." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al eliminar el tipo de gasto", message = ex.Message });
            }
        }
    }
}

