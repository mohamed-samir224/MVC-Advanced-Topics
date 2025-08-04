using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Linkdev.IKEA.DAL.Presistence.Migrations
{
    /// <inheritdoc />
    public partial class LastMigg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Departments");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastModifiedOn",
                table: "Departments",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "Getdate()",
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComputedColumnSql: "Getdate()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationOn",
                table: "Departments",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "Getdate()",
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldDefaultValueSql: "Getdate()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "CreationOn",
                table: "Departments",
                type: "date",
                nullable: false,
                defaultValueSql: "Getdate()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "Getdate()");

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "LastModifiedOn",
                table: "Departments",
                type: "date",
                nullable: false,
                computedColumnSql: "Getdate()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "Getdate()");
        }
    }
}
