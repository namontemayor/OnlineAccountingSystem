using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineAccountingSystem.Models;
using System.Collections.Generic;
using System.Linq;

public class AddTransactionModel : PageModel
{
    private readonly AccountingContext _context;
    [BindProperty]
    public Transaction Transaction { get; set; } = new Transaction { Description = string.Empty };
    [TempData]
    public string? ErrorMessage { get; set; }
    public List<Account> Accounts { get; set; } = new List<Account>();
    [TempData]
    public string? SuccessMessage { get; set; }

    public AddTransactionModel(AccountingContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Accounts = _context.Accounts.ToList();
        Transaction.Date = System.DateTime.Today;
    }

    public IActionResult OnPost()
    {
        Accounts = _context.Accounts.ToList();
        if (Transaction.AccountId == 0)
        {
            ErrorMessage = "Account is required.";
            return Page();
        }
        if (Transaction.Debit == 0 && Transaction.Credit == 0)
        {
            ErrorMessage = "Either Debit or Credit must be entered.";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(Transaction.Description))
        {
            ErrorMessage = "Description is required.";
            return Page();
        }
        try
        {
            _context.Transactions.Add(Transaction);
            _context.SaveChanges();
        }
        catch (System.Exception ex)
        {
            ErrorMessage = $"Error saving transaction: {ex.Message}";
            return Page();
        }
        SuccessMessage = "Transaction saved successfully.";
        return RedirectToPage("/TrialBalance");
    }
}
