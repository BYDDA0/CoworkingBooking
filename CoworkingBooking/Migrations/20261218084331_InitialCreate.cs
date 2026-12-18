using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoworkingBooking.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Workspaces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    PricePerHour = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workspaces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    WorkspaceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Workspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookingServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingServices_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Аренда проектора на время брони", "Проектор", 300m },
                    { 2, "Набор кофе и печенья на человека", "Кофе-брейк", 250m },
                    { 3, "Флипчарт с маркерами", "Флипчарт", 150m },
                    { 4, "Оборудование для ВКС", "Видеоконференция", 400m },
                    { 5, "Пакет 50 листов", "Печать документов", 100m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, "ivanov@mail.ru", "Иванов Иван", "+79001112233" },
                    { 2, "petrova@mail.ru", "Петрова Анна", "+79004445566" },
                    { 3, "sidorov@mail.ru", "Сидоров Олег", "+79007778899" },
                    { 4, "kuznetsova@mail.ru", "Кузнецова Мария", "+79001231212" },
                    { 5, "smirnov@mail.ru", "Смирнов Дмитрий", "+79004564545" }
                });

            migrationBuilder.InsertData(
                table: "Workspaces",
                columns: new[] { "Id", "Capacity", "Name", "PricePerHour", "Type" },
                values: new object[,]
                {
                    { 1, 20, "Open Space A", 500m, "OpenSpace" },
                    { 2, 15, "Open Space B", 450m, "OpenSpace" },
                    { 3, 8, "Переговорная «Восток»", 1200m, "MeetingRoom" },
                    { 4, 6, "Переговорная «Запад»", 1000m, "MeetingRoom" },
                    { 5, 2, "Кабинет «Тихий»", 800m, "Cabinet" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "EndTime", "StartTime", "Status", "UserId", "WorkspaceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Confirmed", 1, 1 },
                    { 2, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Confirmed", 2, 3 },
                    { 3, new DateTime(2025, 6, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 2, 14, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 3, 2 },
                    { 4, new DateTime(2025, 6, 3, 13, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), "Cancelled", 4, 4 },
                    { 5, new DateTime(2025, 6, 4, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), "Confirmed", 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "BookingServices",
                columns: new[] { "Id", "BookingId", "Quantity", "ServiceId" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 1, 3, 2 },
                    { 3, 2, 1, 4 },
                    { 4, 3, 1, 3 },
                    { 5, 5, 2, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_WorkspaceId",
                table: "Bookings",
                column: "WorkspaceId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingServices_BookingId_ServiceId",
                table: "BookingServices",
                columns: new[] { "BookingId", "ServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingServices_ServiceId",
                table: "BookingServices",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingServices");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Workspaces");
        }
    }
}
