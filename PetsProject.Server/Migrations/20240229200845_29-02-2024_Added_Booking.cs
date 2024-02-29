using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetsProject.Server.Migrations
{
    /// <inheritdoc />
    public partial class _29022024_Added_Booking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedById",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedById",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    HotelSpaceId = table.Column<int>(type: "int", nullable: false),
                    AnimalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Booking", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Booking_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "AnimalId",
                        onDelete: ReferentialAction.Restrict,
                        onUpdate: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Booking_HotelSpaces_HotelSpaceId",
                        column: x => x.HotelSpaceId,
                        principalTable: "HotelSpaces",
                        principalColumn: "HotelSpaceId",
                        onDelete: ReferentialAction.Restrict,
                        onUpdate: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Booking_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict,
                        onUpdate: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HotelSpaces_CreatedById",
                table: "HotelSpaces",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HotelSpaces_LastModifiedById",
                table: "HotelSpaces",
                column: "LastModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_AnimalId",
                table: "Booking",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_HotelSpaceId",
                table: "Booking",
                column: "HotelSpaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_UserId",
                table: "Booking",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_User_CreatedById",
                table: "HotelSpaces",
                column: "CreatedById",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_User_LastModifiedById",
                table: "HotelSpaces",
                column: "LastModifiedById",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_User_CreatedById",
                table: "HotelSpaces");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_User_LastModifiedById",
                table: "HotelSpaces");

            migrationBuilder.DropTable(
                name: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_HotelSpaces_CreatedById",
                table: "HotelSpaces");

            migrationBuilder.DropIndex(
                name: "IX_HotelSpaces_LastModifiedById",
                table: "HotelSpaces");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "HotelSpaces");

            migrationBuilder.DropColumn(
                name: "LastModifiedById",
                table: "HotelSpaces");

        }
    }
}
