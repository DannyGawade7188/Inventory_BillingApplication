using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory_BillingApplication.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoginId",
                table: "organizations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoginId",
                table: "organizations");
        }
    }
}
