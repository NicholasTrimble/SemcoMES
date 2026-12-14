using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SemcoMes.Migrations
{
    /// <inheritdoc />
    public partial class AddAndonResolutionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Severity",
                table: "AndonAlerts");

            migrationBuilder.AddColumn<string>(
                name: "ResolutionReason",
                table: "AndonAlerts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAt",
                table: "AndonAlerts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolvedBy",
                table: "AndonAlerts",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResolutionReason",
                table: "AndonAlerts");

            migrationBuilder.DropColumn(
                name: "ResolvedAt",
                table: "AndonAlerts");

            migrationBuilder.DropColumn(
                name: "ResolvedBy",
                table: "AndonAlerts");

            migrationBuilder.AddColumn<int>(
                name: "Severity",
                table: "AndonAlerts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
