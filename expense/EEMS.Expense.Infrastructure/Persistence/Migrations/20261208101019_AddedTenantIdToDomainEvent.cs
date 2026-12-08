using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EEMS.Expense.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedTenantIdToDomainEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "DomainEvents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // events written before this column existed take the tenant of their expense
            migrationBuilder.Sql("""
                UPDATE "DomainEvents" AS d SET "TenantId" = e."TenantId"
                FROM "ExpenseRoots" AS e WHERE e."Id" = d."PrimaryEntityId";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "DomainEvents");
        }
    }
}
