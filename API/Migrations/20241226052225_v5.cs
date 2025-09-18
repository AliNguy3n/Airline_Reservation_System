using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transcations_Passengers_PassengerId",
                table: "Transcations");

            migrationBuilder.DropIndex(
                name: "IX_Transcations_PassengerId",
                table: "Transcations");

            migrationBuilder.DropColumn(
                name: "PassengerId",
                table: "Transcations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PassengerId",
                table: "Transcations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Transcations_PassengerId",
                table: "Transcations",
                column: "PassengerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transcations_Passengers_PassengerId",
                table: "Transcations",
                column: "PassengerId",
                principalTable: "Passengers",
                principalColumn: "PassengerId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
