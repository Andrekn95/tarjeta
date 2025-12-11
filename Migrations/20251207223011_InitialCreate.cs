using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Tarjeta.net.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tarjetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titular = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NumeroTarjeta = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FechaExpiracion = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CVV = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarjetas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tarjetas_NumeroTarjeta",
                table: "tarjetas",
                column: "NumeroTarjeta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tarjetas");
        }
    }
}
