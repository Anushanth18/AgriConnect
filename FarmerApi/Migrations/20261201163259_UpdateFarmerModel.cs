using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmerApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFarmerModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Farmers",
                newName: "FullName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Farmers",
                newName: "Name");
        }
    }
}
