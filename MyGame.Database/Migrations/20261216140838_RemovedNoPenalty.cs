using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyGame.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemovedNoPenalty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoPenaltyForWrongAnswer",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NoPenaltyForWrongAnswer",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
