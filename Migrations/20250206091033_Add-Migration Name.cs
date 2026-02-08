using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddMigrationName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "AssignmentId", "Address", "Completed", "DateAssigned", "EmployeeId", "OwnerFirstName", "OwnerLastName", "Phone", "ProblemDescription" },
                values: new object[] { 2, "Address", false, new DateOnly(2025, 2, 6), 1, "Sam", "Smith", "555-5554", "Description2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "AssignmentId",
                keyValue: 2);
        }
    }
}
