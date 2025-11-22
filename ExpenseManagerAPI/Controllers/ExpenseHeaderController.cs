using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Application.Service.Movement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{
    /// <summary>
    /// Controller para gestionar los encabezados de gastos con soporte OData
    /// </summary>
    public class ExpenseHeaderController : ODataController
    {
        private readonly ExpenseHeaderService _service;

        public ExpenseHeaderController(ExpenseHeaderService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los encabezados de gastos con soporte OData (filter, select, orderby, etc.)
        /// Incluye detalles, tipo de gasto y fondo monetario
        /// </summary>
        [EnableQuery]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseHeaderDto>>> Get()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los encabezados de gastos", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo encabezado de gasto con sus detalles
        /// El TotalAmount se calcula automáticamente sumando todos los Amount de los detalles
        /// Retorna información sobre sobregiros de presupuesto si los hay
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CreateExpenseResponseDto>> Post([FromBody] CreateExpenseDto dto)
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Error de validación", message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al crear el encabezado de gasto", message = ex.Message });
            }
        }
    }
}
