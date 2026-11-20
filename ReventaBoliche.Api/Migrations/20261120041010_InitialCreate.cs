using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ReventaBoliche.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Boliches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boliches", x => x.Id);
                    table.CheckConstraint("CK_Boliches_Capacidad", "[Capacidad] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Dni = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaNac = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Eventos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BolicheId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrecioOriginal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eventos", x => x.Id);
                    table.CheckConstraint("CK_Eventos_PrecioOriginal", "[PrecioOriginal] > 0");
                    table.ForeignKey(
                        name: "FK_Eventos_Boliches_BolicheId",
                        column: x => x.BolicheId,
                        principalTable: "Boliches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Entradas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventoId = table.Column<int>(type: "int", nullable: false),
                    PropietarioId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entradas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Entradas_Eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "Eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entradas_Usuarios_PropietarioId",
                        column: x => x.PropietarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Publicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntradaId = table.Column<int>(type: "int", nullable: false),
                    VendedorId = table.Column<int>(type: "int", nullable: false),
                    PrecioReventa = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaAlta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publicaciones", x => x.Id);
                    table.CheckConstraint("CK_Publicaciones_Precio", "[PrecioReventa] > 0");
                    table.ForeignKey(
                        name: "FK_Publicaciones_Entradas_EntradaId",
                        column: x => x.EntradaId,
                        principalTable: "Entradas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Publicaciones_Usuarios_VendedorId",
                        column: x => x.VendedorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transferencias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PublicacionId = table.Column<int>(type: "int", nullable: false),
                    CompradorId = table.Column<int>(type: "int", nullable: false),
                    PrecioFinal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CodigoNuevo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transferencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transferencias_Publicaciones_PublicacionId",
                        column: x => x.PublicacionId,
                        principalTable: "Publicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transferencias_Usuarios_CompradorId",
                        column: x => x.CompradorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Boliches",
                columns: new[] { "Id", "Capacidad", "Direccion", "Nombre" },
                values: new object[,]
                {
                    { 1, 300, "Av. San Martín 450, Santa Cruz", "Boliche Aura" },
                    { 2, 150, "Calle Libertad 120, Santa Cruz", "Boliche Nébula" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Dni", "Email", "FechaNac", "Nombre" },
                values: new object[,]
                {
                    { 1, "1000001", "ana@example.com", new DateOnly(2002, 5, 14), "Ana Rojas" },
                    { 2, "1000002", "bruno@example.com", new DateOnly(2001, 9, 3), "Bruno Vaca" },
                    { 3, "1000003", "carla@example.com", new DateOnly(2003, 1, 22), "Carla Peña" },
                    { 4, "1000004", "diego@example.com", new DateOnly(2000, 12, 8), "Diego Soliz" }
                });

            migrationBuilder.InsertData(
                table: "Eventos",
                columns: new[] { "Id", "BolicheId", "Estado", "Fecha", "Nombre", "PrecioOriginal" },
                values: new object[,]
                {
                    { 1, 1, "Programado", new DateTime(2027, 2, 20, 23, 0, 0, 0, DateTimeKind.Utc), "Fiesta de Bienvenida 2027", 80m },
                    { 2, 2, "Programado", new DateTime(2027, 3, 6, 23, 0, 0, 0, DateTimeKind.Utc), "Noche de Carnaval", 60m },
                    { 3, 1, "Finalizado", new DateTime(2026, 10, 31, 23, 0, 0, 0, DateTimeKind.Utc), "Panoween", 100m }
                });

            migrationBuilder.InsertData(
                table: "Entradas",
                columns: new[] { "Id", "Codigo", "Estado", "EventoId", "PropietarioId" },
                values: new object[,]
                {
                    { 1, "ENT-SEED-0001", "Valida", 1, 1 },
                    { 2, "ENT-SEED-0002", "EnVenta", 1, 1 },
                    { 3, "ENT-SEED-0003", "Valida", 1, 2 },
                    { 4, "ENT-SEED-0004", "Usada", 1, 3 },
                    { 5, "ENT-SEED-0005", "Anulada", 1, 2 },
                    { 6, "ENT-SEED-0006", "Valida", 3, 3 },
                    { 7, "ENT-SEED-0007", "Valida", 2, 4 }
                });

            migrationBuilder.InsertData(
                table: "Publicaciones",
                columns: new[] { "Id", "EntradaId", "Estado", "FechaAlta", "PrecioReventa", "VendedorId" },
                values: new object[,]
                {
                    { 1, 2, "Activa", new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), 90m, 1 },
                    { 2, 7, "Vendida", new DateTime(2026, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 60m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Transferencias",
                columns: new[] { "Id", "CodigoNuevo", "CompradorId", "Fecha", "PrecioFinal", "PublicacionId" },
                values: new object[] { 1, "ENT-SEED-0007", 4, new DateTime(2026, 11, 3, 15, 30, 0, 0, DateTimeKind.Utc), 60m, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_Entradas_Codigo",
                table: "Entradas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entradas_EventoId_Estado",
                table: "Entradas",
                columns: new[] { "EventoId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_Entradas_PropietarioId",
                table: "Entradas",
                column: "PropietarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_BolicheId",
                table: "Eventos",
                column: "BolicheId");

            migrationBuilder.CreateIndex(
                name: "IX_Publicaciones_EntradaId",
                table: "Publicaciones",
                column: "EntradaId",
                unique: true,
                filter: "[Estado] = 'Activa'");

            migrationBuilder.CreateIndex(
                name: "IX_Publicaciones_VendedorId",
                table: "Publicaciones",
                column: "VendedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Transferencias_CompradorId",
                table: "Transferencias",
                column: "CompradorId");

            migrationBuilder.CreateIndex(
                name: "IX_Transferencias_PublicacionId",
                table: "Transferencias",
                column: "PublicacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Dni",
                table: "Usuarios",
                column: "Dni",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transferencias");

            migrationBuilder.DropTable(
                name: "Publicaciones");

            migrationBuilder.DropTable(
                name: "Entradas");

            migrationBuilder.DropTable(
                name: "Eventos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Boliches");
        }
    }
}
