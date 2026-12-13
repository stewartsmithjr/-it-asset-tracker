using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ItAssetTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    employeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    role = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.employeeId);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    assetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    assetTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    assetType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    make = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    purchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    condition = table.Column<int>(type: "int", nullable: false),
                    assignedToemployeeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.assetId);
                    table.ForeignKey(
                        name: "FK_Assets_Employees_assignedToemployeeId",
                        column: x => x.assignedToemployeeId,
                        principalTable: "Employees",
                        principalColumn: "employeeId");
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    ticketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ticketNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ticketTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ticketDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ticketStatus = table.Column<int>(type: "int", nullable: false),
                    createdDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    linkedAssetassetId = table.Column<int>(type: "int", nullable: false),
                    submittedByemployeeId = table.Column<int>(type: "int", nullable: false),
                    assignedToemployeeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.ticketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Assets_linkedAssetassetId",
                        column: x => x.linkedAssetassetId,
                        principalTable: "Assets",
                        principalColumn: "assetId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_Employees_assignedToemployeeId",
                        column: x => x.assignedToemployeeId,
                        principalTable: "Employees",
                        principalColumn: "employeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Employees_submittedByemployeeId",
                        column: x => x.submittedByemployeeId,
                        principalTable: "Employees",
                        principalColumn: "employeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_assignedToemployeeId",
                table: "Assets",
                column: "assignedToemployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_assignedToemployeeId",
                table: "Tickets",
                column: "assignedToemployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_linkedAssetassetId",
                table: "Tickets",
                column: "linkedAssetassetId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_submittedByemployeeId",
                table: "Tickets",
                column: "submittedByemployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
