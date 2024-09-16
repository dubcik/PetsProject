using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetsProject.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _05032024_add_default_user : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
               table: "Users",
               columns: new[] { "UserId", "DateOfBirth", "Email", "FirstName", "IsActive", "LastName", "Login", "Password", "PhoneNumber", "RoleId", "Salt" },
               values: new object[] { 1, new DateTime(2002, 2, 15, 10, 30, 50, 0, DateTimeKind.Unspecified), "marius.bunescu@amdaris.com", "Marius", true, "Bunescu", "admin", "5Skq+JIpORgFGu9XwmrqowUTK3LOA02u4yuH0bDNByS2UgdwsjQkAqyCbQQ2HwisanAl4xus1iLBYj1RZLTa9w==", "+37300000000", 1, new byte[] { 229, 41, 42, 248, 146, 41, 57, 24, 5, 26, 239, 87, 194, 106, 234, 163, 5, 19, 43, 114, 206, 3, 77, 174, 227, 43, 135, 209, 176, 205, 7, 36 } });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
               table: "Users",
               keyColumn: "UserId",
               keyValue: 1);
        }
    }
}
