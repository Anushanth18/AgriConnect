using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriOfficerApi.Migrations
{
    /// <inheritdoc />
    public partial class LinkFarmerRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RegistrationKey",
                table: "FarmerVerifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FarmerVerifications_RegistrationKey",
                table: "FarmerVerifications",
                column: "RegistrationKey",
                unique: true,
                filter: "[RegistrationKey] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FarmerVerifications_RegistrationKey",
                table: "FarmerVerifications");

            migrationBuilder.DropColumn(
                name: "RegistrationKey",
                table: "FarmerVerifications");
        }
    }
}
