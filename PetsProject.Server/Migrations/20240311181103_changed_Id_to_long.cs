using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PetsProject.Server.Migrations
{
    /// <inheritdoc />
    public partial class changed_Id_to_long : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {   
            //drop
            migrationBuilder.DropForeignKey(
                name: "FK_Users_UserRoles_RoleId",
                table: "Users");
            
            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_Users_LastModifiedById",
                table: "HotelSpaces");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_Users_CreatedById",
                table: "HotelSpaces");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_Hotel_HotelId",
                table: "HotelSpaces");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelSpaces_AnimalTypes_AnimalTypeId",
                table: "HotelSpaces");

            migrationBuilder.DropForeignKey(
                name: "FK_Animals_Clients_ClientId",
                table: "Animals");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Animals_AnimalId",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Users_UserId",
                table: "Booking"); 
            migrationBuilder.DropForeignKey(
                name: "FK_Animals_AnimalTypes_AnimalTypeId",
                table: "Animals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AnimalTypes",
                table: "AnimalTypes");
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles"); 
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_HotelSpaces_HotelSpaceId",
                table: "Booking");
            migrationBuilder.DropPrimaryKey(
                name: "PK_HotelSpaces",
                table: "HotelSpaces");
            migrationBuilder.DropPrimaryKey(
                name: "PK_Hotel",
                table: "Hotel");
            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");
            migrationBuilder.DropPrimaryKey(
                name: "PK_Booking",
                table: "Booking");
            migrationBuilder.DropPrimaryKey(
                name: "PK_Animals",
                table: "Animals");


            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "RoleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.AlterColumn<long>(
                name: "RoleId",
                table: "Users",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Users",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "RoleId",
                table: "UserRoles",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "LastModifiedById",
                table: "HotelSpaces",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "HotelId",
                table: "HotelSpaces",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "CreatedById",
                table: "HotelSpaces",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "AnimalTypeId",
                table: "HotelSpaces",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "HotelSpaceId",
                table: "HotelSpaces",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "HotelId",
                table: "Hotel",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "ClientId",
                table: "Clients",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Booking",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "HotelSpaceId",
                table: "Booking",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "AnimalId",
                table: "Booking",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "BookingId",
                table: "Booking",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "AnimalTypeId",
                table: "AnimalTypes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "ClientId",
                table: "Animals",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "AnimalTypeId",
                table: "Animals",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "AnimalId",
                table: "Animals",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AnimalTypes",
                table: "AnimalTypes",
                column: "AnimalTypeId");
            migrationBuilder.AddPrimaryKey(
                name: "PK_Animals",
                table: "Animals",
                column: "AnimalId");
            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "ClientId");

            // Recreate the PK on Users with the new type
            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HotelSpaces",
                table: "HotelSpaces",
                column: "HotelSpaceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Hotel",
                table: "Hotel",
                column: "HotelId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Booking",
                table: "Booking",
                column: "BookingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Animals_AnimalTypes_AnimalTypeId",
                table: "Animals",
                column: "AnimalTypeId",
                principalTable: "AnimalTypes",
                principalColumn: "AnimalTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Animals_AnimalId",
                table: "Booking",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "AnimalId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Animals_Clients_ClientId",
                table: "Animals",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "ClientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_HotelSpaces_HotelSpaceId",
                table: "Booking",
                column: "HotelSpaceId",
                principalTable: "HotelSpaces",
                principalColumn: "HotelSpaceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_UserRoles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "UserRoles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Cascade);

            // Recreate FK constraints in HotelSpaces
            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_Users_LastModifiedById",
                table: "HotelSpaces",
                column: "LastModifiedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_Users_CreatedById",
                table: "HotelSpaces",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            // Recreate FK constraints in Booking
            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Users_UserId",
                table: "Booking",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_Hotel_HotelId",
                table: "HotelSpaces",
                column: "HotelId",
                principalTable: "Hotel",
                principalColumn: "HotelId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelSpaces_AnimalTypes_AnimalTypeId",
                table: "HotelSpaces",
                column: "AnimalTypeId",
                principalTable: "AnimalTypes",
                principalColumn: "AnimalTypeId",
                onDelete: ReferentialAction.Restrict);


            migrationBuilder.InsertData(
                table: "AnimalTypes",
                columns: new[] { "AnimalTypeId", "Description" },
                values: new object[,]
                {
                    { 1L, "Cat" },
                    { 2L, "Dog" },
                    { 3L, "Snake" },
                    { 4L, "Humster" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "Description", "RoleName" },
                values: new object[,]
                {
                    { 1L, "Admin", "Admin" },
                    { 2L, "Manager", "Manager" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "DateOfBirth", "Email", "FirstName", "IsActive", "LastName", "Login", "Password", "PhoneNumber", "RoleId", "Salt" },
                values: new object[] { 1L, new DateTime(2002, 2, 15, 10, 30, 50, 0, DateTimeKind.Unspecified), "marius.bunescu@amdaris.com", "Marius", true, "Bunescu", "admin", "MLGUmIBcwAoeKCIq5BNXoM2kAbwXHgmddpA65POPdT4R16ejAyrYtluMGVQyEr8XeKsmyCHVg4qzwILSszsryw==", "+37300000000", 1L, new byte[] { 48, 177, 148, 152, 128, 92, 192, 10, 30, 40, 34, 42, 228, 19, 87, 160, 205, 164, 1, 188, 23, 30, 9, 157, 118, 144, 58, 228, 243, 143, 117, 62 } });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "AnimalTypes",
                keyColumn: "AnimalTypeId",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "RoleId",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "RoleId",
                keyValue: 1L);

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "Users",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Users",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "UserRoles",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "LastModifiedById",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "HotelId",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedById",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AnimalTypeId",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "HotelSpaceId",
                table: "HotelSpaces",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "HotelId",
                table: "Hotel",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "Clients",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Booking",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "HotelSpaceId",
                table: "Booking",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AnimalId",
                table: "Booking",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "BookingId",
                table: "Booking",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "AnimalTypeId",
                table: "AnimalTypes",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "Animals",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AnimalTypeId",
                table: "Animals",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "AnimalId",
                table: "Animals",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.InsertData(
                table: "AnimalTypes",
                columns: new[] { "AnimalTypeId", "Description" },
                values: new object[,]
                {
                    { 1, "Cat" },
                    { 2, "Dog" },
                    { 3, "Snake" },
                    { 4, "Humster" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "Description", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin", "Admin" },
                    { 2, "Manager", "Manager" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "DateOfBirth", "Email", "FirstName", "IsActive", "LastName", "Login", "Password", "PhoneNumber", "RoleId", "Salt" },
                values: new object[] { 1, new DateTime(2002, 2, 15, 10, 30, 50, 0, DateTimeKind.Unspecified), "marius.bunescu@amdaris.com", "Marius", true, "Bunescu", "admin", "zB1+G2W7ToDOPZz/oRvTdLZFFn5TexMZjDWNLqeKQVSN6qecxJ+HhKYsgQzZyec4gobGczO2pRADP6vHiE710g==", "+37300000000", 1, new byte[] { 204, 29, 126, 27, 101, 187, 78, 128, 206, 61, 156, 255, 161, 27, 211, 116, 182, 69, 22, 126, 83, 123, 19, 25, 140, 53, 141, 46, 167, 138, 65, 84 } });
        }
    }
}
