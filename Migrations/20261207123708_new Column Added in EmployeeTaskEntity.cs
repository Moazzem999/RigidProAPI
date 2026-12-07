using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RigidProAPI.Migrations
{
    /// <inheritdoc />
    public partial class newColumnAddedinEmployeeTaskEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ApprovedBy",
                table: "EmployeeTasks",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedOn",
                table: "EmployeeTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaskStatus",
                table: "EmployeeTasks",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeTasks_ApprovedBy",
                table: "EmployeeTasks",
                column: "ApprovedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeTasks_Users_ApprovedBy",
                table: "EmployeeTasks",
                column: "ApprovedBy",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeTasks_Users_ApprovedBy",
                table: "EmployeeTasks");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeTasks_ApprovedBy",
                table: "EmployeeTasks");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "EmployeeTasks");

            migrationBuilder.DropColumn(
                name: "ApprovedOn",
                table: "EmployeeTasks");

            migrationBuilder.DropColumn(
                name: "TaskStatus",
                table: "EmployeeTasks");
        }
    }
}
