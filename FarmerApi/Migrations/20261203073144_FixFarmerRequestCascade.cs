using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmerApi.Migrations
{
    /// <inheritdoc />
    public partial class FixFarmerRequestCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FarmerRequests_Farmers_FarmerId",
                table: "FarmerRequests");

            migrationBuilder.AddForeignKey(
                name: "FK_FarmerRequests_Farmers_FarmerId",
                table: "FarmerRequests",
                column: "FarmerId",
                principalTable: "Farmers",
                principalColumn: "FarmerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FarmerRequests_Farmers_FarmerId",
                table: "FarmerRequests");

            migrationBuilder.AddForeignKey(
                name: "FK_FarmerRequests_Farmers_FarmerId",
                table: "FarmerRequests",
                column: "FarmerId",
                principalTable: "Farmers",
                principalColumn: "FarmerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
