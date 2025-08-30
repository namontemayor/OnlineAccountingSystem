namespace OnlineAccountingSystem.Models
{
    public class AccountBalance
    {
    public int AccountId { get; set; }
    public string? Code { get; set; }
    public string? AccountName { get; set; }
    public string? AccountType { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal Balance { get; set; }
    }
}
