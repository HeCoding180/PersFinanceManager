using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersFinanceManager.Database.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddStaticExpenseLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StaticExpenseLinks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StaticExpenseId = table.Column<Guid>(type: "uuid", nullable: false),
                    BeneficiaryId = table.Column<Guid>(type: "uuid", nullable: true),
                    MatchType = table.Column<string>(type: "text", nullable: false),
                    Pattern = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaticExpenseLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticExpenseLinks_Beneficiaries_BeneficiaryId",
                        column: x => x.BeneficiaryId,
                        principalTable: "Beneficiaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StaticExpenseLinks_StaticExpenses_StaticExpenseId",
                        column: x => x.StaticExpenseId,
                        principalTable: "StaticExpenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaticExpenseLinks_BeneficiaryId",
                table: "StaticExpenseLinks",
                column: "BeneficiaryId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticExpenseLinks_StaticExpenseId",
                table: "StaticExpenseLinks",
                column: "StaticExpenseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaticExpenseLinks");
        }
    }
}
