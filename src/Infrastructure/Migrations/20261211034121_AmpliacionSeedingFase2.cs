using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AmpliacionSeedingFase2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CuadrillaTecnicos",
                columns: table => new
                {
                    CuadrillaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TecnicoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuadrillaTecnicos", x => new { x.CuadrillaId, x.TecnicoId });
                    table.ForeignKey(
                        name: "FK_CuadrillaTecnicos_Cuadrillas_CuadrillaId",
                        column: x => x.CuadrillaId,
                        principalTable: "Cuadrillas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuadrillaTecnicos_Tecnicos_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Tecnicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Herramientas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Herramientas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Materiales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materiales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumosOrden",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrdenServicioId = table.Column<Guid>(type: "uuid", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumosOrden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumosOrden_Materiales_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materiales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumosOrden_OrdenesServicio_OrdenServicioId",
                        column: x => x.OrdenServicioId,
                        principalTable: "OrdenesServicio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Direccion", "Identificacion", "IsDeleted", "LastModifiedAt", "Nombre" },
                values: new object[,]
                {
                    { new Guid("a1000001-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Barrio Obrero, San Cristóbal, Táchira", "V-20567891", false, null, "Ana Lucía Contreras" },
                    { new Guid("a1000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "La Guayana, San Cristóbal, Táchira", "J-41234567-8", false, null, "Conjunto Residencial La Colina C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pirineos, San Cristóbal, Táchira", "V-19876543", false, null, "Roberto Enrique Molina" },
                    { new Guid("a1000001-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Av. Libertador, San Cristóbal, Táchira", "J-30987654-1", false, null, "Comercializadora Andina C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Las Acacias, San Cristóbal, Táchira", "V-22334455", false, null, "Daniela Sofía Rincón" },
                    { new Guid("a1000001-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Centro, San Cristóbal, Táchira", "J-40112233-4", false, null, "Edificio Torre Centro C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "La Concordia, San Cristóbal, Táchira", "V-17654321", false, null, "Francisco Javier Méndez" },
                    { new Guid("a1000001-0000-4000-8000-000000000013"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pueblo Nuevo, San Cristóbal, Táchira", "J-39887766-5", false, null, "Residencias Parque Real C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000014"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Barrio Sucre, San Cristóbal, Táchira", "V-21445566", false, null, "Gabriela Alejandra Suárez" },
                    { new Guid("a1000001-0000-4000-8000-000000000015"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Av. 19 de Abril, San Cristóbal, Táchira", "J-41556677-8", false, null, "Servicios Médicos del Táchira C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000016"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pirineos II, San Cristóbal, Táchira", "V-18991234", false, null, "Manuel Antonio Paredes" },
                    { new Guid("a1000001-0000-4000-8000-000000000017"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "La Guayana, San Cristóbal, Táchira", "J-40223344-5", false, null, "Condominio Los Naranjos C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000018"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Paramillo, San Cristóbal, Táchira", "V-23112233", false, null, "Valentina Carolina Duarte" },
                    { new Guid("a1000001-0000-4000-8000-000000000019"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Centro, San Cristóbal, Táchira", "J-38776655-2", false, null, "Panadería La Estación C.A." },
                    { new Guid("a1000001-0000-4000-8000-000000000020"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Urbanización Mérida, San Cristóbal, Táchira", "V-20119988", false, null, "Andrés Felipe Cáceres" }
                });

            migrationBuilder.InsertData(
                table: "Contratos",
                columns: new[] { "Id", "BudgetAmount", "ClienteId", "CreatedAt", "DeletedAt", "FechaFin", "FechaInicio", "IsDeleted", "LastModifiedAt", "NumeroContrato" },
                values: new object[,]
                {
                    { new Guid("b2000001-0000-4000-8000-000000000004"), 7352.00m, new Guid("a1000001-0000-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-004" },
                    { new Guid("b2000001-0000-4000-8000-000000000005"), 8065.00m, new Guid("a1000001-0000-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-005" },
                    { new Guid("b2000001-0000-4000-8000-000000000021"), 19473.00m, new Guid("a1000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-021" },
                    { new Guid("b2000001-0000-4000-8000-000000000022"), 20186.00m, new Guid("a1000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-022" },
                    { new Guid("b2000001-0000-4000-8000-000000000023"), 20899.00m, new Guid("a1000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-023" },
                    { new Guid("b2000001-0000-4000-8000-000000000024"), 21612.00m, new Guid("a1000001-0000-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-024" },
                    { new Guid("b2000001-0000-4000-8000-000000000025"), 22325.00m, new Guid("a1000001-0000-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-025" }
                });

            migrationBuilder.InsertData(
                table: "CuadrillaTecnicos",
                columns: new[] { "CuadrillaId", "TecnicoId" },
                values: new object[,]
                {
                    { new Guid("d4000001-0000-4000-8000-000000000001"), new Guid("c3000001-0000-4000-8000-000000000001") },
                    { new Guid("d4000001-0000-4000-8000-000000000001"), new Guid("c3000001-0000-4000-8000-000000000002") },
                    { new Guid("d4000001-0000-4000-8000-000000000002"), new Guid("c3000001-0000-4000-8000-000000000003") }
                });

            migrationBuilder.InsertData(
                table: "Cuadrillas",
                columns: new[] { "Id", "Codigo", "CreatedAt", "DeletedAt", "IsDeleted", "LastModifiedAt", "Responsable" },
                values: new object[] { new Guid("d4000001-0000-4000-8000-000000000003"), "CUA-003", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, null, "Andrés Felipe Morales" });

            migrationBuilder.InsertData(
                table: "OrdenesServicio",
                columns: new[] { "Id", "ContratoId", "CreatedAt", "CuadrillaId", "DeletedAt", "Estado", "FechaFinProgramada", "FechaInicioProgramada", "IsDeleted", "LastModifiedAt", "NumeroOrden" },
                values: new object[,]
                {
                    { new Guid("e5000002-0000-4000-8000-000000000008"), new Guid("b2000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 14, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-008" },
                    { new Guid("e5000002-0000-4000-8000-000000000009"), new Guid("b2000001-0000-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 15, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-009" },
                    { new Guid("e5000002-0000-4000-8000-000000000051"), new Guid("b2000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 11, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 11, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-051" },
                    { new Guid("e5000002-0000-4000-8000-000000000052"), new Guid("b2000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Asignada", new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-052" },
                    { new Guid("e5000002-0000-4000-8000-000000000059"), new Guid("b2000001-0000-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 18, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-059" },
                    { new Guid("e5000002-0000-4000-8000-000000000060"), new Guid("b2000001-0000-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-060" }
                });

            migrationBuilder.InsertData(
                table: "Tecnicos",
                columns: new[] { "Id", "Codigo", "CreatedAt", "DeletedAt", "Especialidad", "IsDeleted", "LastModifiedAt", "Nombre" },
                values: new object[,]
                {
                    { new Guid("c3000001-0000-4000-8000-000000000005"), "TEC-005", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Electricidad", false, null, "Daniel Enrique Vargas" },
                    { new Guid("c3000001-0000-4000-8000-000000000006"), "TEC-006", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plomería", false, null, "José Manuel Cárdenas" },
                    { new Guid("c3000001-0000-4000-8000-000000000007"), "TEC-007", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Climatización", false, null, "Ricardo Antonio Pérez" },
                    { new Guid("c3000001-0000-4000-8000-000000000008"), "TEC-008", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Refrigeración", false, null, "Samuel David Rangel" },
                    { new Guid("c3000001-0000-4000-8000-000000000009"), "TEC-009", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Mantenimiento general", false, null, "Carlos Andrés Medina" },
                    { new Guid("c3000001-0000-4000-8000-000000000010"), "TEC-010", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Electricidad", false, null, "Javier Alejandro Torres" }
                });

            migrationBuilder.InsertData(
                table: "Contratos",
                columns: new[] { "Id", "BudgetAmount", "ClienteId", "CreatedAt", "DeletedAt", "FechaFin", "FechaInicio", "IsDeleted", "LastModifiedAt", "NumeroContrato" },
                values: new object[,]
                {
                    { new Guid("b2000001-0000-4000-8000-000000000006"), 8778.00m, new Guid("a1000001-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-006" },
                    { new Guid("b2000001-0000-4000-8000-000000000007"), 9491.00m, new Guid("a1000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-007" },
                    { new Guid("b2000001-0000-4000-8000-000000000008"), 10204.00m, new Guid("a1000001-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-008" },
                    { new Guid("b2000001-0000-4000-8000-000000000009"), 10917.00m, new Guid("a1000001-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-009" },
                    { new Guid("b2000001-0000-4000-8000-000000000010"), 11630.00m, new Guid("a1000001-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-010" },
                    { new Guid("b2000001-0000-4000-8000-000000000011"), 12343.00m, new Guid("a1000001-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-011" },
                    { new Guid("b2000001-0000-4000-8000-000000000012"), 13056.00m, new Guid("a1000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-012" },
                    { new Guid("b2000001-0000-4000-8000-000000000013"), 13769.00m, new Guid("a1000001-0000-4000-8000-000000000013"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-013" },
                    { new Guid("b2000001-0000-4000-8000-000000000014"), 14482.00m, new Guid("a1000001-0000-4000-8000-000000000014"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-014" },
                    { new Guid("b2000001-0000-4000-8000-000000000015"), 15195.00m, new Guid("a1000001-0000-4000-8000-000000000015"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2024-015" },
                    { new Guid("b2000001-0000-4000-8000-000000000016"), 15908.00m, new Guid("a1000001-0000-4000-8000-000000000016"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-016" },
                    { new Guid("b2000001-0000-4000-8000-000000000017"), 16621.00m, new Guid("a1000001-0000-4000-8000-000000000017"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-017" },
                    { new Guid("b2000001-0000-4000-8000-000000000018"), 17334.00m, new Guid("a1000001-0000-4000-8000-000000000018"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-018" },
                    { new Guid("b2000001-0000-4000-8000-000000000019"), 18047.00m, new Guid("a1000001-0000-4000-8000-000000000019"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-019" },
                    { new Guid("b2000001-0000-4000-8000-000000000020"), 18760.00m, new Guid("a1000001-0000-4000-8000-000000000020"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-020" },
                    { new Guid("b2000001-0000-4000-8000-000000000026"), 23038.00m, new Guid("a1000001-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-026" },
                    { new Guid("b2000001-0000-4000-8000-000000000027"), 23751.00m, new Guid("a1000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-027" },
                    { new Guid("b2000001-0000-4000-8000-000000000028"), 24464.00m, new Guid("a1000001-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-028" },
                    { new Guid("b2000001-0000-4000-8000-000000000029"), 33593.00m, new Guid("a1000001-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 11, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-029" },
                    { new Guid("b2000001-0000-4000-8000-000000000030"), 34510.00m, new Guid("a1000001-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-030" },
                    { new Guid("b2000001-0000-4000-8000-000000000031"), 7427.00m, new Guid("a1000001-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 7, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-031" },
                    { new Guid("b2000001-0000-4000-8000-000000000032"), 8344.00m, new Guid("a1000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 8, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-032" },
                    { new Guid("b2000001-0000-4000-8000-000000000033"), 14500.00m, new Guid("a1000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-033" },
                    { new Guid("b2000001-0000-4000-8000-000000000034"), 9200.00m, new Guid("a1000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2025-034" },
                    { new Guid("b2000001-0000-4000-8000-000000000035"), 19800.00m, new Guid("a1000001-0000-4000-8000-000000000015"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, null, "CONT-2026-035" }
                });

            migrationBuilder.InsertData(
                table: "CuadrillaTecnicos",
                columns: new[] { "CuadrillaId", "TecnicoId" },
                values: new object[] { new Guid("d4000001-0000-4000-8000-000000000003"), new Guid("c3000001-0000-4000-8000-000000000004") });

            migrationBuilder.InsertData(
                table: "OrdenesServicio",
                columns: new[] { "Id", "ContratoId", "CreatedAt", "CuadrillaId", "DeletedAt", "Estado", "FechaFinProgramada", "FechaInicioProgramada", "IsDeleted", "LastModifiedAt", "NumeroOrden" },
                values: new object[,]
                {
                    { new Guid("e5000002-0000-4000-8000-000000000025"), new Guid("b2000001-0000-4000-8000-000000000021"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 12, 22, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 12, 22, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-025" },
                    { new Guid("e5000002-0000-4000-8000-000000000026"), new Guid("b2000001-0000-4000-8000-000000000022"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 12, 25, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 12, 25, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-026" },
                    { new Guid("e5000002-0000-4000-8000-000000000027"), new Guid("b2000001-0000-4000-8000-000000000023"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2026, 3, 19, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-027" },
                    { new Guid("e5000002-0000-4000-8000-000000000028"), new Guid("b2000001-0000-4000-8000-000000000024"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 11, 1, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-028" },
                    { new Guid("e5000002-0000-4000-8000-000000000029"), new Guid("b2000001-0000-4000-8000-000000000025"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 3, 24, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 24, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-029" },
                    { new Guid("e5000002-0000-4000-8000-000000000033"), new Guid("b2000001-0000-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 12, 25, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 12, 25, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-033" },
                    { new Guid("e5000002-0000-4000-8000-000000000034"), new Guid("b2000001-0000-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 3, 19, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-034" },
                    { new Guid("e5000002-0000-4000-8000-000000000050"), new Guid("b2000001-0000-4000-8000-000000000021"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 8, 13, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 8, 13, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-050" },
                    { new Guid("e5000002-0000-4000-8000-000000000010"), new Guid("b2000001-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2024, 5, 11, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 5, 11, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-010" },
                    { new Guid("e5000002-0000-4000-8000-000000000011"), new Guid("b2000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 6, 2, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 2, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-011" },
                    { new Guid("e5000002-0000-4000-8000-000000000012"), new Guid("b2000001-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 8, 26, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 8, 26, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-012" },
                    { new Guid("e5000002-0000-4000-8000-000000000013"), new Guid("b2000001-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 3, 19, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-013" },
                    { new Guid("e5000002-0000-4000-8000-000000000014"), new Guid("b2000001-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 2, 9, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 2, 9, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-014" },
                    { new Guid("e5000002-0000-4000-8000-000000000015"), new Guid("b2000001-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 11, 24, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 11, 24, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-015" },
                    { new Guid("e5000002-0000-4000-8000-000000000016"), new Guid("b2000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2024, 3, 28, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 3, 28, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-016" },
                    { new Guid("e5000002-0000-4000-8000-000000000017"), new Guid("b2000001-0000-4000-8000-000000000013"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 5, 10, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 5, 10, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-017" },
                    { new Guid("e5000002-0000-4000-8000-000000000018"), new Guid("b2000001-0000-4000-8000-000000000014"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 8, 2, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 8, 2, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-018" },
                    { new Guid("e5000002-0000-4000-8000-000000000019"), new Guid("b2000001-0000-4000-8000-000000000015"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 2, 3, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 2, 3, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-019" },
                    { new Guid("e5000002-0000-4000-8000-000000000020"), new Guid("b2000001-0000-4000-8000-000000000016"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2026, 1, 17, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 17, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-020" },
                    { new Guid("e5000002-0000-4000-8000-000000000021"), new Guid("b2000001-0000-4000-8000-000000000017"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2026, 4, 11, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 11, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-021" },
                    { new Guid("e5000002-0000-4000-8000-000000000022"), new Guid("b2000001-0000-4000-8000-000000000018"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 2, 13, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 2, 13, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-022" },
                    { new Guid("e5000002-0000-4000-8000-000000000023"), new Guid("b2000001-0000-4000-8000-000000000019"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 4, 16, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 4, 16, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-023" },
                    { new Guid("e5000002-0000-4000-8000-000000000024"), new Guid("b2000001-0000-4000-8000-000000000020"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2025, 7, 10, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 10, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-024" },
                    { new Guid("e5000002-0000-4000-8000-000000000030"), new Guid("b2000001-0000-4000-8000-000000000026"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2025, 6, 16, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 16, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-030" },
                    { new Guid("e5000002-0000-4000-8000-000000000031"), new Guid("b2000001-0000-4000-8000-000000000027"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 11, 8, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 8, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-031" },
                    { new Guid("e5000002-0000-4000-8000-000000000032"), new Guid("b2000001-0000-4000-8000-000000000028"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 12, 2, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-032" },
                    { new Guid("e5000002-0000-4000-8000-000000000035"), new Guid("b2000001-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 11, 1, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-035" },
                    { new Guid("e5000002-0000-4000-8000-000000000036"), new Guid("b2000001-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 3, 24, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 3, 24, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-036" },
                    { new Guid("e5000002-0000-4000-8000-000000000037"), new Guid("b2000001-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2024, 6, 16, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 16, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-037" },
                    { new Guid("e5000002-0000-4000-8000-000000000038"), new Guid("b2000001-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 11, 8, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 11, 8, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-038" },
                    { new Guid("e5000002-0000-4000-8000-000000000039"), new Guid("b2000001-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 12, 2, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-039" },
                    { new Guid("e5000002-0000-4000-8000-000000000040"), new Guid("b2000001-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 2, 24, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 2, 24, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-040" },
                    { new Guid("e5000002-0000-4000-8000-000000000041"), new Guid("b2000001-0000-4000-8000-000000000012"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 9, 19, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 9, 19, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-041" },
                    { new Guid("e5000002-0000-4000-8000-000000000042"), new Guid("b2000001-0000-4000-8000-000000000013"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2024, 8, 12, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 8, 12, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-042" },
                    { new Guid("e5000002-0000-4000-8000-000000000043"), new Guid("b2000001-0000-4000-8000-000000000014"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2024, 5, 24, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 5, 24, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-043" },
                    { new Guid("e5000002-0000-4000-8000-000000000044"), new Guid("b2000001-0000-4000-8000-000000000015"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2024, 9, 26, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 9, 26, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-044" },
                    { new Guid("e5000002-0000-4000-8000-000000000045"), new Guid("b2000001-0000-4000-8000-000000000016"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2025, 11, 9, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 9, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-045" },
                    { new Guid("e5000002-0000-4000-8000-000000000046"), new Guid("b2000001-0000-4000-8000-000000000017"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2026, 2, 1, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 1, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-046" },
                    { new Guid("e5000002-0000-4000-8000-000000000047"), new Guid("b2000001-0000-4000-8000-000000000018"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Finalizada", new DateTime(2025, 8, 6, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 8, 6, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-047" },
                    { new Guid("e5000002-0000-4000-8000-000000000048"), new Guid("b2000001-0000-4000-8000-000000000019"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "Finalizada", new DateTime(2025, 7, 19, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 19, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-048" },
                    { new Guid("e5000002-0000-4000-8000-000000000049"), new Guid("b2000001-0000-4000-8000-000000000020"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Finalizada", new DateTime(2025, 10, 12, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 12, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-049" },
                    { new Guid("e5000002-0000-4000-8000-000000000053"), new Guid("b2000001-0000-4000-8000-000000000029"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "Asignada", new DateTime(2026, 12, 13, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-053" },
                    { new Guid("e5000002-0000-4000-8000-000000000054"), new Guid("b2000001-0000-4000-8000-000000000030"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "Asignada", new DateTime(2026, 12, 14, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 14, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-054" },
                    { new Guid("e5000002-0000-4000-8000-000000000055"), new Guid("b2000001-0000-4000-8000-000000000031"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "En ejecución", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-055" },
                    { new Guid("e5000002-0000-4000-8000-000000000056"), new Guid("b2000001-0000-4000-8000-000000000032"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000003"), null, "En ejecución", new DateTime(2026, 12, 16, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 16, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-056" },
                    { new Guid("e5000002-0000-4000-8000-000000000057"), new Guid("b2000001-0000-4000-8000-000000000033"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000001"), null, "En ejecución", new DateTime(2026, 12, 17, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 17, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-057" },
                    { new Guid("e5000002-0000-4000-8000-000000000058"), new Guid("b2000001-0000-4000-8000-000000000035"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("d4000001-0000-4000-8000-000000000002"), null, "En ejecución", new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-058" },
                    { new Guid("e5000002-0000-4000-8000-000000000061"), new Guid("b2000001-0000-4000-8000-000000000029"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 18, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-061" },
                    { new Guid("e5000002-0000-4000-8000-000000000062"), new Guid("b2000001-0000-4000-8000-000000000030"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 18, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-062" },
                    { new Guid("e5000002-0000-4000-8000-000000000063"), new Guid("b2000001-0000-4000-8000-000000000031"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Pendiente", new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-063" },
                    { new Guid("e5000002-0000-4000-8000-000000000064"), new Guid("b2000001-0000-4000-8000-000000000032"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Cancelada", new DateTime(2026, 12, 18, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-064" },
                    { new Guid("e5000002-0000-4000-8000-000000000065"), new Guid("b2000001-0000-4000-8000-000000000033"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Cancelada", new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), false, null, "OS-2026-065" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumosOrden_MaterialId",
                table: "ConsumosOrden",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumosOrden_OrdenServicioId",
                table: "ConsumosOrden",
                column: "OrdenServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_CuadrillaTecnicos_TecnicoId",
                table: "CuadrillaTecnicos",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Herramientas_Codigo",
                table: "Herramientas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Materiales_Codigo",
                table: "Materiales",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsumosOrden");

            migrationBuilder.DropTable(
                name: "CuadrillaTecnicos");

            migrationBuilder.DropTable(
                name: "Herramientas");

            migrationBuilder.DropTable(
                name: "Materiales");

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000034"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000011"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000012"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000013"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000014"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000015"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000016"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000017"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000018"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000019"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000020"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000021"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000022"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000023"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000024"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000025"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000026"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000027"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000028"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000029"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000030"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000031"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000032"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000033"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000034"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000035"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000036"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000037"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000038"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000039"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000040"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000041"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000042"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000043"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000044"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000045"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000046"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000047"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000048"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000049"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000050"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000051"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000052"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000053"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000054"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000055"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000056"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000057"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000058"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000059"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000060"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000061"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000062"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000063"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000064"));

            migrationBuilder.DeleteData(
                table: "OrdenesServicio",
                keyColumn: "Id",
                keyValue: new Guid("e5000002-0000-4000-8000-000000000065"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Tecnicos",
                keyColumn: "Id",
                keyValue: new Guid("c3000001-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000029"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000030"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000031"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000032"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000033"));

            migrationBuilder.DeleteData(
                table: "Contratos",
                keyColumn: "Id",
                keyValue: new Guid("b2000001-0000-4000-8000-000000000035"));

            migrationBuilder.DeleteData(
                table: "Cuadrillas",
                keyColumn: "Id",
                keyValue: new Guid("d4000001-0000-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: new Guid("a1000001-0000-4000-8000-000000000020"));
        }
    }
}
