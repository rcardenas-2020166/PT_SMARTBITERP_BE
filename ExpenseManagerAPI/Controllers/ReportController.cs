using ExpenseManager.Application.DTO.Reports;
using ExpenseManager.Application.Service.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExpenseManager.API.Controllers
{
    /// <summary>
    /// Controller para generar reportes con soporte OData
    /// </summary>
    public class ReportController : ODataController
    {
        private readonly MovementReportService _service;

        public ReportController(MovementReportService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene el reporte de movimientos (depósitos y gastos) ordenados por fecha descendente
        /// </summary>
        [EnableQuery]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovementReportDto>>> Get()
        {
            try
            {
                var result = await _service.GetMovementsReportAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener el reporte de movimientos", message = ex.Message });
            }
        }
    }
}
