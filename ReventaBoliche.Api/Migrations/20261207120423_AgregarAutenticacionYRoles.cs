using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReventaBoliche.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAutenticacionYRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Rol" },
                values: new object[] { "100000.c2VtaWxsYS1yZXZlbnRhLTE=.zN9P+6LlxnGA5uiqZ8JXs2CqXeQGdbFvg3YPWf9lxz0=", "Estudiante" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "PasswordHash", "Rol" },
                values: new object[] { "100000.c2VtaWxsYS1yZXZlbnRhLTE=.zN9P+6LlxnGA5uiqZ8JXs2CqXeQGdbFvg3YPWf9lxz0=", "Estudiante" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "PasswordHash", "Rol" },
                values: new object[] { "100000.c2VtaWxsYS1yZXZlbnRhLTE=.zN9P+6LlxnGA5uiqZ8JXs2CqXeQGdbFvg3YPWf9lxz0=", "Estudiante" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "PasswordHash", "Rol" },
                values: new object[] { "100000.c2VtaWxsYS1yZXZlbnRhLTE=.zN9P+6LlxnGA5uiqZ8JXs2CqXeQGdbFvg3YPWf9lxz0=", "Estudiante" });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Dni", "Email", "FechaNac", "Nombre", "PasswordHash", "Rol" },
                values: new object[] { 5, "1000005", "admin@example.com", new DateOnly(1995, 3, 1), "Administrador", "100000.c2VtaWxsYS1yZXZlbnRhLTE=.PsE/HqUhxf+3+inwKbdByb8pRNy4bRI6z8RzzxKT8NQ=", "Administrador" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Usuarios");
        }
    }
}
