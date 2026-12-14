using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class UpadateTaskAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "TaskAttachments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedId",
                table: "TaskAttachments",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DelFlag",
                table: "TaskAttachments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "TaskAttachments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedId",
                table: "TaskAttachments",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "CreatedId",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "DelFlag",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "TaskAttachments");

            migrationBuilder.DropColumn(
                name: "UpdatedId",
                table: "TaskAttachments");
        }
    }
}
