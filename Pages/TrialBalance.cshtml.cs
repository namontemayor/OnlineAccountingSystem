
using ClosedXML.Excel;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OnlineAccountingSystem.Models;
using System.Linq;

public class TrialBalanceModel : PageModel
{
    private readonly AccountingContext _context;
    public List<AccountBalance> AccountBalances { get; set; } = new List<AccountBalance>();

    public TrialBalanceModel(AccountingContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
    var accounts = _context.Accounts.OrderBy(a => a.Code).ToList();
    foreach (var account in accounts)
        {
            var debits = _context.Transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Debit);
            var credits = _context.Transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Credit);
            AccountBalances.Add(new AccountBalance
            {
                AccountId = account.Id,
                Code = account.Code,
                AccountName = account.Name,
                AccountType = account.Type,
                Debit = debits,
                Credit = credits,
                Balance = debits - credits
            });
        }
    }

    public IActionResult OnGetDownloadExcel()
    {
        var accounts = _context.Accounts.ToList();
        var transactions = _context.Transactions.ToList();
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("TrialBalance");
        worksheet.Cell(1, 1).Value = "Account ID";
        worksheet.Cell(1, 2).Value = "Account Name";
        worksheet.Cell(1, 3).Value = "Type";
        worksheet.Cell(1, 4).Value = "Debit";
        worksheet.Cell(1, 5).Value = "Credit";
        worksheet.Cell(1, 6).Value = "Balance";
        int row = 2;
        foreach (var account in accounts)
        {
            var debits = transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Debit);
            var credits = transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Credit);
            worksheet.Cell(row, 1).Value = account.Id;
            worksheet.Cell(row, 2).Value = account.Name;
            worksheet.Cell(row, 3).Value = account.Type;
            worksheet.Cell(row, 4).Value = debits;
            worksheet.Cell(row, 5).Value = credits;
            worksheet.Cell(row, 6).Value = debits - credits;
            row++;
        }
        worksheet.Cell(row, 3).Value = "Totals:";
        worksheet.Cell(row, 4).Value = transactions.Sum(t => t.Debit);
        worksheet.Cell(row, 5).Value = transactions.Sum(t => t.Credit);
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TrialBalance.xlsx");
    }

    public IActionResult OnPostUpdate(int accountId, decimal Debit, decimal Credit)
    {
        // Find all transactions for this account and update the first one (or create if none)
        var transaction = _context.Transactions.FirstOrDefault(t => t.AccountId == accountId);
        if (transaction != null)
        {
            transaction.Debit = Debit;
            transaction.Credit = Credit;
            _context.SaveChanges();
        }
        else
        {
            _context.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Debit = Debit,
                Credit = Credit,
                Date = System.DateTime.Today,
                Description = "Manual update from TrialBalance"
            });
            _context.SaveChanges();
        }
        return RedirectToPage();
    }
}

// ...existing code...
