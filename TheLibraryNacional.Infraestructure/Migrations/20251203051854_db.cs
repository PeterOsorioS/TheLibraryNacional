using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheLibraryNacional.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class db : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "autores",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    apellidos = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_autores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "editoriales",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    sede = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_editoriales", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "libros",
                columns: table => new
                {
                    ISBN = table.Column<int>(type: "int", nullable: false),
                    editoriales_id = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    sinopsis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    n_paginas = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_libros", x => x.ISBN);
                    table.ForeignKey(
                        name: "FK_libros_editoriales_editoriales_id",
                        column: x => x.editoriales_id,
                        principalTable: "editoriales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "autores_has_libros",
                columns: table => new
                {
                    autores_id = table.Column<int>(type: "int", nullable: false),
                    Libros_ISBN = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_autores_has_libros", x => new { x.autores_id, x.Libros_ISBN });
                    table.ForeignKey(
                        name: "FK_autores_has_libros_autores_autores_id",
                        column: x => x.autores_id,
                        principalTable: "autores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_autores_has_libros_libros_Libros_ISBN",
                        column: x => x.Libros_ISBN,
                        principalTable: "libros",
                        principalColumn: "ISBN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_autores_apellidos",
                table: "autores",
                column: "apellidos");

            migrationBuilder.CreateIndex(
                name: "IX_autores_nombre",
                table: "autores",
                column: "nombre");

            migrationBuilder.CreateIndex(
                name: "IX_autores_has_libros_autores_id",
                table: "autores_has_libros",
                column: "autores_id");

            migrationBuilder.CreateIndex(
                name: "IX_autores_has_libros_Libros_ISBN",
                table: "autores_has_libros",
                column: "Libros_ISBN");

            migrationBuilder.CreateIndex(
                name: "IX_editoriales_nombre",
                table: "editoriales",
                column: "nombre");

            migrationBuilder.CreateIndex(
                name: "IX_libros_editoriales_id_titulo",
                table: "libros",
                columns: new[] { "editoriales_id", "titulo" });

            migrationBuilder.CreateIndex(
                name: "IX_libros_titulo",
                table: "libros",
                column: "titulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "autores_has_libros");

            migrationBuilder.DropTable(
                name: "autores");

            migrationBuilder.DropTable(
                name: "libros");

            migrationBuilder.DropTable(
                name: "editoriales");
        }
    }
}
