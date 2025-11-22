using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Application.Service.Movement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{
    /// <summary>
    /// Controller para gestionar los presupuestos con soporte OData
    /// </summary>
    public class BudgetController : ODataController
    {
        private readonly BudgetService _service;

        public BudgetController(BudgetService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene el reporte consolidado de presupuestos para un mes y año específicos
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<BudgetResponseDto>> Get([FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest(new { error = "El mes debe estar entre 1 y 12" });
                }

                if (year < 2000 || year > 2100)
                {
                    return BadRequest(new { error = "El año debe ser válido" });
                }

                var result = await _service.GetBudgetReportAsync(month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener el reporte de presupuestos", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo presupuesto
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CreateBudgetDto>> Post([FromBody] CreateBudgetDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _service.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al crear el presupuesto", message = ex.Message });
            }
        }
    }
}
