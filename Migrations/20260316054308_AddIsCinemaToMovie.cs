using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webfilm.Migrations
{
    /// <inheritdoc />
    public partial class AddIsCinemaToMovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCinema",
                table: "Movies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCinema",
                table: "Movies");
        }
    }
}
