namespace ExpenseManager.Application.DTO.Maintenance
{
    public class ExpenseTypeDto
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public string ExpenseTypeName { get; set; } = string.Empty;
        public bool ExpenseTypeState { get; set; }
        public DateTime? ExpenseTypeDateCreated { get; set; }
        public DateTime? ExpenseTypeDateModified { get; set; }
    }

    public class UpdateCreateExpenseTypeDto
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public string ExpenseTypeName { get; set; } = string.Empty;
        public bool ExpenseTypeState { get; set; }
    }
}
