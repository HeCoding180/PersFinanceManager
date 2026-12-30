using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersFinanceManager.Database.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class AddIncomeStreams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncomeStreams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    PeriodCount = table.Column<int>(type: "INTEGER", nullable: false),
                    PeriodUnit = table.Column<string>(type: "TEXT", nullable: false),
                    ColorIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomeStreams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IncomeDeductions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    IncomeStreamId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<decimal>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncomeDeductions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncomeDeductions_IncomeStreams_IncomeStreamId",
                        column: x => x.IncomeStreamId,
                        principalTable: "IncomeStreams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncomeDeductions_IncomeStreamId",
                table: "IncomeDeductions",
                column: "IncomeStreamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncomeDeductions");

            migrationBuilder.DropTable(
                name: "IncomeStreams");
        }
    }
}
