using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineAccountingSystem.Migrations
{
    /// <inheritdoc />
    public partial class MakeAccountCodeRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Accounts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "Accounts");
        }
    }
}
