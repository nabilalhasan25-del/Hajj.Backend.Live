using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hajj.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupAndSupervisor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArrivalDate",
                table: "Pilgrims",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatteryLevel",
                table: "Pilgrims",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirth",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DepartureDate",
                table: "Pilgrims",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FloorNumber",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                table: "Pilgrims",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GroupMemberId",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KinshipRelation",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Pilgrims",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Pilgrims",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "RoomType",
                table: "Pilgrims",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supervisors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supervisors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Supervisors_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Pilgrims",
                columns: new[] { "Id", "ArrivalDate", "BatteryLevel", "BloodGroup", "CreatedAt", "CurrentMedications", "CurrentStatus", "DateOfBirth", "DepartureDate", "DisplayId", "EmergencyContactName", "EmergencyContactPhone", "FlightNumber", "FloorNumber", "FullName", "GroupId", "GroupMemberId", "HealthNotes", "HotelName", "KinshipRelation", "Latitude", "LocationName", "Longitude", "Nationality", "PassportNumber", "RoomNumber", "RoomType", "UniqueToken", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), null, 85, 0, new DateTime(2026, 4, 18, 12, 0, 0, 0, DateTimeKind.Utc), null, 0, "", null, "HJ-2026-1001", "", "", "", "4", "أحمد الراجحي", null, "101", null, "", "ابن", 21.422499999999999, "منطقة الحرم", 39.8262, "سعودي", "A1234567", "", "عامة", "token-1001", null },
                    { new Guid("22222222-2222-2222-2222-222222222222"), null, 12, 0, new DateTime(2026, 4, 18, 12, 0, 0, 0, DateTimeKind.Utc), null, 1, "", null, "HJ-2026-1002", "", "", "", "2", "فاطمة منصور", null, "205", null, "", "زوج", 21.408899999999999, "العزيزية", 39.858699999999999, "مصرية", "E2233445", "", "خاصة", "token-1002", null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), null, 95, 0, new DateTime(2026, 4, 18, 12, 0, 0, 0, DateTimeKind.Utc), null, 0, "", null, "HJ-2026-1003", "", "", "", "4", "يوسف الغامدي", null, "102", null, "", "أخ", 21.4133, "مشعر منى", 39.893300000000004, "سعودي", "A9988776", "", "عامة", "token-1003", null },
                    { new Guid("44444444-4444-4444-4444-444444444444"), null, 5, 0, new DateTime(2026, 4, 18, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "", null, "HJ-2026-1004", "", "", "", "1", "محمد إبراهيم", null, "301", null, "", "ابن", 21.423500000000001, "منطقة الحرم", 39.827199999999998, "إندونيسي", "I5566778", "", "عامة", "token-1004", null },
                    { new Guid("55555555-5555-5555-5555-555555555555"), null, 60, 0, new DateTime(2026, 4, 18, 12, 0, 0, 0, DateTimeKind.Utc), null, 0, "", null, "HJ-2026-1005", "", "", "", "2", "زينب علي", null, "206", null, "", "أب", 21.407900000000001, "العزيزية", 39.859699999999997, "باكستانية", "P4433221", "", "خاصة", "token-1005", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pilgrims_GroupId",
                table: "Pilgrims",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Supervisors_GroupId",
                table: "Supervisors",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pilgrims_Groups_GroupId",
                table: "Pilgrims",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pilgrims_Groups_GroupId",
                table: "Pilgrims");

            migrationBuilder.DropTable(
                name: "Supervisors");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Pilgrims_GroupId",
                table: "Pilgrims");

            migrationBuilder.DeleteData(
                table: "Pilgrims",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Pilgrims",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Pilgrims",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Pilgrims",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Pilgrims",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DropColumn(
                name: "ArrivalDate",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "BatteryLevel",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "DepartureDate",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "FloorNumber",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "GroupMemberId",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "KinshipRelation",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Pilgrims");

            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "Pilgrims");
        }
    }
}
