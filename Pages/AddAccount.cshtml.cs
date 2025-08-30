using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineAccountingSystem.Models;

public class AddAccountModel : PageModel
{
    private readonly AccountingContext _context;
    [BindProperty]
    public Account Account { get; set; } = new Account { Code = string.Empty, Name = string.Empty, Type = string.Empty };

    public AddAccountModel(AccountingContext context)
    {
        _context = context;
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        _context.Accounts.Add(Account);
        _context.SaveChanges();
        return RedirectToPage("/TrialBalance");
    }
}