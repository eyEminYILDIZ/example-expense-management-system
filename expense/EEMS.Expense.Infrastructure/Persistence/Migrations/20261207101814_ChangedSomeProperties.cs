using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EEMS.Expense.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedSomeProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ExpenseApprovals",
                newName: "UserMessage");

            migrationBuilder.AlterColumn<double>(
                name: "Amount",
                table: "ExpenseRoots",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<int>(
                name: "Index",
                table: "ExpenseApprovals",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Index",
                table: "ExpenseApprovals");

            migrationBuilder.RenameColumn(
                name: "UserMessage",
                table: "ExpenseApprovals",
                newName: "Description");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "ExpenseRoots",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");
        }
    }
}
