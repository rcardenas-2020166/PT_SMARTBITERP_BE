namespace ExpenseManager.Domain.Entities.Movement
{
    public class ExpenseDetail
    {
        public int ExpenseDetailId { get; set; }
        public int ExpenseHeaderId { get; set; }
        public int ExpenseTypeId { get; set; }
        public decimal Amount { get; set; }

        public virtual ExpenseHeader ExpenseHeader { get; set; } = null!;
        public virtual Maintenance.ExpenseType ExpenseType { get; set; } = null!;
    }
}
