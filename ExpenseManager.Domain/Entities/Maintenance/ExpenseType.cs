using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Domain.Entities.Maintenance
{
    public class ExpenseType
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public string ExpenseTypeName { get; set; } = string.Empty;
        public bool ExpenseTypeState { get; set; } = true;

        [Column(TypeName = "datetime2(0)")]
        public DateTime ExpenseTypeDateCreated { get; set; } = DateTime.Now;
        
        [Column(TypeName = "datetime2(0)")]
        public DateTime? ExpenseTypeDateModified { get; set; }
    }
}
