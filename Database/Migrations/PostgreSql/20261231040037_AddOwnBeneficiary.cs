using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersFinanceManager.Database.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class AddOwnBeneficiary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnBeneficiaryId",
                table: "VariableExpenses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VariableExpenses_OwnBeneficiaryId",
                table: "VariableExpenses",
                column: "OwnBeneficiaryId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariableExpenses_Beneficiaries_OwnBeneficiaryId",
                table: "VariableExpenses",
                column: "OwnBeneficiaryId",
                principalTable: "Beneficiaries",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariableExpenses_Beneficiaries_OwnBeneficiaryId",
                table: "VariableExpenses");

            migrationBuilder.DropIndex(
                name: "IX_VariableExpenses_OwnBeneficiaryId",
                table: "VariableExpenses");

            migrationBuilder.DropColumn(
                name: "OwnBeneficiaryId",
                table: "VariableExpenses");
        }
    }
}
