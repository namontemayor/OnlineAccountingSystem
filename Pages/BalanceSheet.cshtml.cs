using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineAccountingSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

public class BalanceSheetModel : Microsoft.AspNetCore.Mvc.RazorPages.PageModel
{
    private readonly AccountingContext _context;
    public List<AccountBalance> AccountBalances { get; set; } = new List<AccountBalance>();

    public BalanceSheetModel(AccountingContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        var accounts = _context.Accounts.ToList();
        foreach (var account in accounts)
        {
            var debits = _context.Transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Debit);
            var credits = _context.Transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Credit);
            AccountBalances.Add(new AccountBalance
            {
                AccountName = account.Name,
                AccountType = account.Type,
                Debit = debits,
                Credit = credits,
                Balance = debits - credits
            });
        }
    }

    public Microsoft.AspNetCore.Mvc.IActionResult OnGetDownloadExcel()
    {
        var accounts = _context.Accounts.ToList();
        var transactions = _context.Transactions.ToList();
        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var worksheet = workbook.Worksheets.Add("BalanceSheet");
        worksheet.Cell(1, 1).Value = "Account Name";
        worksheet.Cell(1, 2).Value = "Type";
        worksheet.Cell(1, 3).Value = "Debit";
        worksheet.Cell(1, 4).Value = "Credit";
        worksheet.Cell(1, 5).Value = "Balance";
        int row = 2;
        foreach (var account in accounts)
        {
            var debits = transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Debit);
            var credits = transactions.Where(t => t.AccountId == account.Id).Sum(t => t.Credit);
            worksheet.Cell(row, 1).Value = account.Name;
            worksheet.Cell(row, 2).Value = account.Type;
            worksheet.Cell(row, 3).Value = debits;
            worksheet.Cell(row, 4).Value = credits;
            worksheet.Cell(row, 5).Value = debits - credits;
            row++;
        }
        worksheet.Cell(row, 2).Value = "Totals:";
        worksheet.Cell(row, 3).Value = transactions.Sum(t => t.Debit);
        worksheet.Cell(row, 4).Value = transactions.Sum(t => t.Credit);
        using var stream = new System.IO.MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, System.IO.SeekOrigin.Begin);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BalanceSheet.xlsx");
    }
}
