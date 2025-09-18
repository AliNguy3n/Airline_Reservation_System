using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "Checkins",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Checkins_AccountId",
                table: "Checkins",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Checkins_Accounts_AccountId",
                table: "Checkins",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Checkins_Accounts_AccountId",
                table: "Checkins");

            migrationBuilder.DropIndex(
                name: "IX_Checkins_AccountId",
                table: "Checkins");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Checkins");
        }
    }
}
