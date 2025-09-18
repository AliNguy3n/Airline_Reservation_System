using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class v10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transcations_Tickets_TicketId",
                table: "Transcations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transcations",
                table: "Transcations");

            migrationBuilder.RenameTable(
                name: "Transcations",
                newName: "Transactions");

            migrationBuilder.RenameIndex(
                name: "IX_Transcations_TicketId",
                table: "Transactions",
                newName: "IX_Transactions_TicketId");

            migrationBuilder.AddColumn<decimal>(
                name: "BaggageRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BusinessMealRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BusinessRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EconomyMealRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EconomyRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LoungePrice",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PremiumMealRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PremiumRate",
                table: "FlightBookingDTO",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions",
                column: "TranscationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Tickets_TicketId",
                table: "Transactions",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Tickets_TicketId",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BaggageRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "BusinessMealRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "BusinessRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "EconomyMealRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "EconomyRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "LoungePrice",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "PremiumMealRate",
                table: "FlightBookingDTO");

            migrationBuilder.DropColumn(
                name: "PremiumRate",
                table: "FlightBookingDTO");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "Transcations");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_TicketId",
                table: "Transcations",
                newName: "IX_Transcations_TicketId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transcations",
                table: "Transcations",
                column: "TranscationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transcations_Tickets_TicketId",
                table: "Transcations",
                column: "TicketId",
                principalTable: "Tickets",
                principalColumn: "TicketId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
