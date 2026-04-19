using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace daw_back.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alergenos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NombreEs = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NombreEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrdenMostrado = table.Column<int>(type: "int", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alergenos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumOrdenacion = table.Column<int>(type: "int", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Idiomas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Idiomas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReglasApertura",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    TipoServicio = table.Column<int>(type: "int", nullable: false),
                    HorarioApertura = table.Column<TimeOnly>(type: "time", nullable: false),
                    HorarioCierre = table.Column<TimeOnly>(type: "time", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReglasApertura", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosAdmin",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosAdmin", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Zonas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    NumOrdenacion = table.Column<int>(type: "int", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zonas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subcategorias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumOrdenacion = table.Column<int>(type: "int", nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subcategorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subcategorias_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaTraducciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdiomaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaTraducciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoriaTraducciones_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoriaTraducciones_Idiomas_IdiomaId",
                        column: x => x.IdiomaId,
                        principalTable: "Idiomas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoReserva = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NombreCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmailCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TelefonoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HorarioReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoReserva = table.Column<int>(type: "int", nullable: false),
                    ZonaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumComensales = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CanceladoEl = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservas_Zonas_ZonaId",
                        column: x => x.ZonaId,
                        principalTable: "Zonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ZonaTraducciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZonaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdiomaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonaTraducciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZonaTraducciones_Idiomas_IdiomaId",
                        column: x => x.IdiomaId,
                        principalTable: "Idiomas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ZonaTraducciones_Zonas_ZonaId",
                        column: x => x.ZonaId,
                        principalTable: "Zonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubcategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEl = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificadoEl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Platos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Platos_Subcategorias_SubcategoriaId",
                        column: x => x.SubcategoriaId,
                        principalTable: "Subcategorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubcategoriaTraducciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubcategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdiomaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubcategoriaTraducciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubcategoriaTraducciones_Idiomas_IdiomaId",
                        column: x => x.IdiomaId,
                        principalTable: "Idiomas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubcategoriaTraducciones_Subcategorias_SubcategoriaId",
                        column: x => x.SubcategoriaId,
                        principalTable: "Subcategorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlergenosPlatos",
                columns: table => new
                {
                    PlatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlergenoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlergenosPlatos", x => new { x.PlatoId, x.AlergenoId });
                    table.ForeignKey(
                        name: "FK_AlergenosPlatos_Alergenos_AlergenoId",
                        column: x => x.AlergenoId,
                        principalTable: "Alergenos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlergenosPlatos_Platos_PlatoId",
                        column: x => x.PlatoId,
                        principalTable: "Platos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatoTraducciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdiomaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatoTraducciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatoTraducciones_Idiomas_IdiomaId",
                        column: x => x.IdiomaId,
                        principalTable: "Idiomas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlatoTraducciones_Platos_PlatoId",
                        column: x => x.PlatoId,
                        principalTable: "Platos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alergenos_Codigo",
                table: "Alergenos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AlergenosPlatos_AlergenoId",
                table: "AlergenosPlatos",
                column: "AlergenoId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaTraduccion_CategoriaId_IdiomaId",
                table: "CategoriaTraducciones",
                columns: new[] { "CategoriaId", "IdiomaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaTraducciones_IdiomaId",
                table: "CategoriaTraducciones",
                column: "IdiomaId");

            migrationBuilder.CreateIndex(
                name: "IX_Idiomas_Codigo",
                table: "Idiomas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Platos_CategoriaId",
                table: "Platos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Platos_SubcategoriaId",
                table: "Platos",
                column: "SubcategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatoTraduccion_PlatoId_IdiomaId",
                table: "PlatoTraducciones",
                columns: new[] { "PlatoId", "IdiomaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlatoTraducciones_IdiomaId",
                table: "PlatoTraducciones",
                column: "IdiomaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReglasApertura_DiaSemana_TipoServicio",
                table: "ReglasApertura",
                columns: new[] { "DiaSemana", "TipoServicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_CodigoReserva",
                table: "Reservas",
                column: "CodigoReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ZonaId",
                table: "Reservas",
                column: "ZonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Subcategorias_CategoriaId",
                table: "Subcategorias",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_SubcategoriaTraduccion_SubcategoriaId_IdiomaId",
                table: "SubcategoriaTraducciones",
                columns: new[] { "SubcategoriaId", "IdiomaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubcategoriaTraducciones_IdiomaId",
                table: "SubcategoriaTraducciones",
                column: "IdiomaId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosAdmin_Email",
                table: "UsuariosAdmin",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zonas_Codigo",
                table: "Zonas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZonaTraduccion_ZonaId_IdiomaId",
                table: "ZonaTraducciones",
                columns: new[] { "ZonaId", "IdiomaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZonaTraducciones_IdiomaId",
                table: "ZonaTraducciones",
                column: "IdiomaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlergenosPlatos");

            migrationBuilder.DropTable(
                name: "CategoriaTraducciones");

            migrationBuilder.DropTable(
                name: "PlatoTraducciones");

            migrationBuilder.DropTable(
                name: "ReglasApertura");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "SubcategoriaTraducciones");

            migrationBuilder.DropTable(
                name: "UsuariosAdmin");

            migrationBuilder.DropTable(
                name: "ZonaTraducciones");

            migrationBuilder.DropTable(
                name: "Alergenos");

            migrationBuilder.DropTable(
                name: "Platos");

            migrationBuilder.DropTable(
                name: "Idiomas");

            migrationBuilder.DropTable(
                name: "Zonas");

            migrationBuilder.DropTable(
                name: "Subcategorias");

            migrationBuilder.DropTable(
                name: "Categorias");
        }
    }
}
