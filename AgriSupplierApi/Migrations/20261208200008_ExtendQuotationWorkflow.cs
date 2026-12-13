using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSupplierApi.Migrations;

/// <inheritdoc />
public partial class _20261208200008_ExtendQuotationWorkflow : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AvailableStock",
            table: "Quotations",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "EstimatedDeliveryDate",
            table: "Quotations",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AvailableStock",
            table: "Quotations");

        migrationBuilder.DropColumn(
            name: "EstimatedDeliveryDate",
            table: "Quotations");
    }
}
