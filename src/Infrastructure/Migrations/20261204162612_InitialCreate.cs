using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Identificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Direccion = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cuadrillas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Responsable = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuadrillas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tecnicos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Especialidad = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contratos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroContrato = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BudgetAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contratos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesServicio",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroOrden = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FechaInicioProgramada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFinProgramada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    ContratoId = table.Column<Guid>(type: "uuid", nullable: false),
                    CuadrillaId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesServicio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesServicio_Contratos_ContratoId",
                        column: x => x.ContratoId,
                        principalTable: "Contratos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesServicio_Cuadrillas_CuadrillaId",
                        column: x => x.CuadrillaId,
                        principalTable: "Cuadrillas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Direccion", "Identificacion", "IsDeleted", "LastModifiedAt", "Nombre" },
                values: new object[,]
                {
                    { new Guid("a1000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Av. España, Barrio Obrero, San Cristóbal, Táchira", "V-18456789", false, null, "Carlos Eduardo Ramírez" },
                    { new Guid("a1000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pueblo Nuevo, Calle 14, San Cristóbal, Táchira", "V-21345678", false, null, "María Fernanda Pérez" },
                    { new Guid("a1000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Zona Industrial de Paramillo, San Cristóbal, Táchira", "J-40123456-7", false, null, "Inversiones Los Andes C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Av. 19 de Abril, San Cristóbal, Táchira", "J-29876543-2", false, null, "Residencias El Mirador C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Urbanización Mérida, La Concordia, San Cristóbal, Táchira", "V-16789432", false, null, "José Antonio Hernández" }
                });

            migrationBuilder.InsertData(
                table: "Cuadrillas",
                columns: new[] { "Id", "Codigo", "CreatedAt", "DeletedAt", "IsDeleted", "LastModifiedAt", "Responsable" },
                values: new object[,]
                {
                    { new Guid("d4000001-0000-4000-8000-000000000001"), "CUA-001", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, false, null, "Luis Alberto Gómez" },
                    { new Guid("d4000001-0000-4000-8000-000000000002"), "CUA-002", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, false, null, "Pedro José Castillo" }
                });

            migrationBuilder.InsertData(
                table: "Tecnicos",
                columns: new[] { "Id", "Codigo", "CreatedAt", "DeletedAt", "Especialidad", "IsDeleted", "LastModifiedAt", "Nombre" },
                values: new object[,]
                {
                    { new Guid("c3000001-0000-4000-8000-000000000001"), "TEC-001", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Climatización", false, null, "Luis Alberto Gómez" },
                    { new Guid("c3000001-0000-4000-8000-000000000002"), "TEC-002", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plomería", false, null, "Pedro José Castillo" },
                    { new Guid("c3000001-0000-4000-8000-000000000003"), "TEC-003", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Electricidad", false, null, "Andrés Felipe Morales" },
                    { new Guid("c3000001-0000-4000-8000-000000000004"), "TEC-004", new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, "Mantenimiento general", false, null, "Miguel Ángel Rojas" }
                });

            migrationBuilder.InsertData(
                table: "Contratos",
                columns: new[] { "Id", "BudgetAmount", "ClienteId", "CreatedAt", "DeletedAt", "FechaFin", "FechaInicio", "IsDeleted", "LastModifiedAt", "NumeroContrato" },
                values: new object[,]
                {
                    { new Guid("b2000001-0000-4000-8000-000000000001"), 12500.00m, new Guid("a1000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 12, 31, 0, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-001" },
                    { new Guid("b2000001-0000-4000-8000-000000000002"), 28500.00m, new Guid("a1000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 12, 20, 0, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-002" },
                    { new Guid("b2000001-0000-4000-8000-000000000003"), 8500.00m, new Guid("a1000001-0000-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 6, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-003" }
                });

            migrationBuilder.InsertData(
                table: "OrdenesServicio",
                columns: new[] { "Id", "ContratoId", "CreatedAt", "CuadrillaId", "DeletedAt", "Estado", "FechaFinProgramada", "FechaInicioProgramada", "IsDeleted", "LastModifiedAt", "NumeroOrden" },
                values: new object[,]
                {
                    { new Guid("e5000001-0000-4000-8000-000000000001"), new Guid("b2000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 10, 12, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 10, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-001" },
                    { new Guid("e5000001-0000-4000-8000-000000000002"), new Guid("b2000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "En ejecución", new DateTime(2026, 12, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-002" },
                    { new Guid("e5000001-0000-4000-8000-000000000003"), new Guid("b2000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2026, 11, 20, 14, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 20, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-003" },
                    { new Guid("e5000001-0000-4000-8000-000000000004"), new Guid("b2000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Pendiente", new DateTime(2026, 12, 6, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-004" },
                    { new Guid("e5000001-0000-4000-8000-000000000005"), new Guid("b2000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 7, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 7, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-005" },
                    { new Guid("e5000001-0000-4000-8000-000000000006"), new Guid("b2000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 8, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-006" },
                    { new Guid("e5000001-0000-4000-8000-000000000007"), new Guid("b2000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "En ejecución", new DateTime(2026, 12, 9, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 9, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-007" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Identificacion",
                table: "Clientes",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_ClienteId",
                table: "Contratos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_NumeroContrato",
                table: "Contratos",
                column: "NumeroContrato",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cuadrillas_Codigo",
                table: "Cuadrillas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_ContratoId",
                table: "OrdenesServicio",
                column: "ContratoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_CuadrillaId",
                table: "OrdenesServicio",
                column: "CuadrillaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_NumeroOrden",
                table: "OrdenesServicio",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tecnicos_Codigo",
                table: "Tecnicos",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenesServicio");

            migrationBuilder.DropTable(
                name: "Tecnicos");

            migrationBuilder.DropTable(
                name: "Contratos");

            migrationBuilder.DropTable(
                name: "Cuadrillas");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
