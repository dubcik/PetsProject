using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetsProject.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Change_booking_Date_on_from_to_Date : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BookingDate",
                table: "Booking",
                newName: "BookingDateTo");

            migrationBuilder.AddColumn<DateTime>(
                name: "BookingDateFrom",
                table: "Booking",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1L,
                columns: new[] { "Password", "Salt" },
                values: new object[] { "8n11luAyNPsvC0YQiwx9edlvDognOCVEjLwNhv25jq+RB+Xsw3KSKdXvd17FhdCfVRzgFIGNDsO//j++7ycqXw==", new byte[] { 242, 125, 117, 150, 224, 50, 52, 251, 47, 11, 70, 16, 139, 12, 125, 121, 217, 111, 14, 136, 39, 56, 37, 68, 140, 188, 13, 134, 253, 185, 142, 175 } });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingDateFrom",
                table: "Booking");

            migrationBuilder.RenameColumn(
                name: "BookingDateTo",
                table: "Booking",
                newName: "BookingDate");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1L,
                columns: new[] { "Password", "Salt" },
                values: new object[] { "VbmoBtah/rL41mKYQpZFcDgHcGFj1nUkIJgcQNIP0U2Kz9kXvPoqdQ/7fYo9J/7c8q7hM533EWuSkbIftx4yOw==", new byte[] { 85, 185, 168, 6, 214, 161, 254, 178, 248, 214, 98, 152, 66, 150, 69, 112, 56, 7, 112, 97, 99, 214, 117, 36, 32, 152, 28, 64, 210, 15, 209, 77 } });
        }
    }
}
