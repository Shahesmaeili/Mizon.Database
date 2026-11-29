using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261129114529_AddClientIdentityLookupIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_ClientUsernames_Username_IsActive",
            table: "ClientUsernames",
            columns: new[] { "Username", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "IX_ClientEmails_Email_IsActive",
            table: "ClientEmails",
            columns: new[] { "Email", "IsActive" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ClientUsernames_Username_IsActive",
            table: "ClientUsernames");

        migrationBuilder.DropIndex(
            name: "IX_ClientEmails_Email_IsActive",
            table: "ClientEmails");
    }
}
