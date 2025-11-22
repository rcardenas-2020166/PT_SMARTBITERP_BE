using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Application.Service.Movement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{
    /// <summary>
    /// Controller para gestionar los depósitos con soporte OData
    /// </summary>
    public class DepositController : ODataController
    {
        private readonly DepositService _service;

        public DepositController(DepositService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los depósitos con soporte OData (filter, select, orderby, etc.)
        /// </summary>
        [EnableQuery]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepositDto>>> Get()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los depósitos", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo depósito y actualiza el balance del fondo monetario
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CreateDepositDto>> Post([FromBody] CreateDepositDto dto)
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
                return StatusCode(500, new { error = "Error al crear el depósito", message = ex.Message });
            }
        }
    }
}
