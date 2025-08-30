namespace OnlineAccountingSystem.Models
{
    public class Account
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; } // Asset, Liability, Equity, Revenue, Expense
    [System.ComponentModel.DataAnnotations.Required]
    public required string Code { get; set; } // Account code
    }
}
