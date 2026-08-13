using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pos.BranchService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "branch");

            migrationBuilder.CreateTable(
                name: "Branches",
                schema: "branch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    IsMain = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Active"),
                    ReceiptHeader = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AllowNegativeStock = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BranchOperatingHours",
                schema: "branch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<byte>(type: "tinyint", nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    CloseTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchOperatingHours", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PosTerminals",
                schema: "branch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DeviceCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Active"),
                    LastActiveAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosTerminals", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Branches_TenantId",
                schema: "branch",
                table: "Branches",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Branches_TenantId_Code",
                schema: "branch",
                table: "Branches",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Branches_TenantId_IsMain",
                schema: "branch",
                table: "Branches",
                columns: new[] { "TenantId", "IsMain" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchOperatingHours_BranchId",
                schema: "branch",
                table: "BranchOperatingHours",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchOperatingHours_TenantId",
                schema: "branch",
                table: "BranchOperatingHours",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchOperatingHours_TenantId_BranchId_DayOfWeek",
                schema: "branch",
                table: "BranchOperatingHours",
                columns: new[] { "TenantId", "BranchId", "DayOfWeek" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PosTerminals_BranchId",
                schema: "branch",
                table: "PosTerminals",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PosTerminals_TenantId",
                schema: "branch",
                table: "PosTerminals",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PosTerminals_TenantId_DeviceCode",
                schema: "branch",
                table: "PosTerminals",
                columns: new[] { "TenantId", "DeviceCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Branches",
                schema: "branch");

            migrationBuilder.DropTable(
                name: "BranchOperatingHours",
                schema: "branch");

            migrationBuilder.DropTable(
                name: "PosTerminals",
                schema: "branch");
        }
    }
}
