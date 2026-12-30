using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersFinanceManager.Database.Migrations.Sqlite
{
    /// <inheritdoc />
    public partial class AddVariableExpenses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Beneficiaries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beneficiaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beneficiaries_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "VariableExpenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BeneficiaryId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Time = table.Column<TimeOnly>(type: "TEXT", nullable: true),
                    HasOwnCategory = table.Column<bool>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariableExpenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariableExpenses_Beneficiaries_BeneficiaryId",
                        column: x => x.BeneficiaryId,
                        principalTable: "Beneficiaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_VariableExpenses_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beneficiaries_CategoryId",
                table: "Beneficiaries",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Beneficiaries_Name",
                table: "Beneficiaries",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VariableExpenses_BeneficiaryId",
                table: "VariableExpenses",
                column: "BeneficiaryId");

            migrationBuilder.CreateIndex(
                name: "IX_VariableExpenses_CategoryId",
                table: "VariableExpenses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_VariableExpenses_Date",
                table: "VariableExpenses",
                column: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VariableExpenses");

            migrationBuilder.DropTable(
                name: "Beneficiaries");
        }
    }
}
