namespace ExpenseManager.Application.DTO.Reports
{
    public class MovementReportDto
    {
        public int Id { get; set; } // ID único secuencial para la lista
        public string MovementType { get; set; } = string.Empty; // "Depósito" o "Gasto"
        public int OriginalId { get; set; } // ID original del depósito o gasto
        public DateTime Date { get; set; }
        public int MonetaryFundId { get; set; }
        public string MonetaryFundName { get; set; } = string.Empty;
        public string MonetaryFundCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Observations { get; set; }
        
        // Campos específicos de Expense
        public char? DocumentType { get; set; }
        public string? CommerceName { get; set; }
        public bool? HasOverdraft { get; set; }
    }
}
