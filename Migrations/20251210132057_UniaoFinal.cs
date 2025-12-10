using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace architech.Migrations
{
    /// <inheritdoc />
    public partial class UniaoFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documentos_Categorias_CategoriaId",
                table: "Documentos");

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaId",
                table: "Documentos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Localizacao",
                table: "Documentos",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "Documentos",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TextoExtraido",
                table: "Documentos",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "Documentos",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Documentos_Categorias_CategoriaId",
                table: "Documentos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documentos_Categorias_CategoriaId",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "Localizacao",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "Nome",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "TextoExtraido",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Documentos");

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaId",
                table: "Documentos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Documentos_Categorias_CategoriaId",
                table: "Documentos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
