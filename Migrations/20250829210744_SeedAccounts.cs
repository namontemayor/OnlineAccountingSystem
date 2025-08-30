using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineAccountingSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Code", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "1000", "Cash", "Asset" },
                    { 2, "1010", "Bank Account", "Asset" },
                    { 3, "1100", "Accounts Receivable", "Asset" },
                    { 4, "1200", "Inventory", "Asset" },
                    { 5, "1300", "Prepaid Expenses", "Asset" },
                    { 6, "1500", "Equipment", "Asset" },
                    { 7, "2000", "Accounts Payable", "Liability" },
                    { 8, "2100", "Accrued Expenses", "Liability" },
                    { 9, "2200", "Taxes Payable", "Liability" },
                    { 10, "2300", "Loan Payable", "Liability" },
                    { 11, "3000", "Common Stock", "Equity" },
                    { 12, "3100", "Retained Earnings", "Equity" },
                    { 13, "4000", "Sales Revenue", "Revenue" },
                    { 14, "4100", "Service Revenue", "Revenue" },
                    { 15, "5000", "Rent Expense", "Expense" },
                    { 16, "5100", "Utilities Expense", "Expense" },
                    { 17, "5200", "Salaries Expense", "Expense" },
                    { 18, "5300", "Office Supplies Expense", "Expense" },
                    { 19, "5400", "Depreciation Expense", "Expense" },
                    { 20, "5500", "Miscellaneous Expense", "Expense" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
