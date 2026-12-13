using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSupplierApi.Migrations;

/// <inheritdoc />
public partial class _20261208153046_AddSupplierPasswordHash : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PasswordHash",
            table: "Suppliers",
            type: "nvarchar(512)",
            maxLength: 512,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PasswordHash",
            table: "Suppliers");
    }
}
