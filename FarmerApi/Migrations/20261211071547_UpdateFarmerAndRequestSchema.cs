using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmerApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFarmerAndRequestSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Farmers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "VerificationKey",
                table: "Farmers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryLocation",
                table: "FarmerRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ItemName",
                table: "FarmerRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PreferredDeliveryDate",
                table: "FarmerRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedQuotationId",
                table: "FarmerRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedSupplierId",
                table: "FarmerRequests",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Farmers");

            migrationBuilder.DropColumn(
                name: "VerificationKey",
                table: "Farmers");

            migrationBuilder.DropColumn(
                name: "DeliveryLocation",
                table: "FarmerRequests");

            migrationBuilder.DropColumn(
                name: "ItemName",
                table: "FarmerRequests");

            migrationBuilder.DropColumn(
                name: "PreferredDeliveryDate",
                table: "FarmerRequests");

            migrationBuilder.DropColumn(
                name: "SelectedQuotationId",
                table: "FarmerRequests");

            migrationBuilder.DropColumn(
                name: "SelectedSupplierId",
                table: "FarmerRequests");
        }
    }
}
