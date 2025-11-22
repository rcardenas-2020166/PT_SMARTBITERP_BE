using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Domain.Entities.Movement
{
    public class Budget
    {
        public int BudgetId { get; set; }
        public int ExpenseTypeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BudgetAmount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public virtual Maintenance.ExpenseType ExpenseType { get; set; } = null!;
    }
}


