using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webfilm.Migrations
{
    /// <inheritdoc />
    public partial class AddMagicLinkColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MagicLinkExpiry",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MagicLinkToken",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MagicLinkExpiry",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "MagicLinkToken",
                table: "Users");
        }
    }
}
