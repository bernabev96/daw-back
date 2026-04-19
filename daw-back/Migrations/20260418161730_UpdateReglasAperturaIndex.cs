using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace daw_back.Migrations
{
    /// <inheritdoc />
    public partial class UpdateReglasAperturaIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReglasApertura_DiaSemana_TipoServicio",
                table: "ReglasApertura");

            migrationBuilder.CreateIndex(
                name: "IX_ReglasApertura_DiaSemana_TipoServicio",
                table: "ReglasApertura",
                columns: new[] { "DiaSemana", "TipoServicio" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReglasApertura_DiaSemana_TipoServicio",
                table: "ReglasApertura");

            migrationBuilder.CreateIndex(
                name: "IX_ReglasApertura_DiaSemana_TipoServicio",
                table: "ReglasApertura",
                columns: new[] { "DiaSemana", "TipoServicio" },
                unique: true);
        }
    }
}
