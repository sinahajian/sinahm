using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations;

/// <inheritdoc />
public partial class _20261207202117_AddFavoriteBooksAndProjectAppLinks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AndroidUrl",
            table: "Projects",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "IosUrl",
            table: "Projects",
            type: "text",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "FavoriteBooks",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CoverImageUrl = table.Column<string>(type: "text", nullable: false),
                Author = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FavoriteBooks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FavoriteBookTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FavoriteBookId = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FavoriteBookTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_FavoriteBookTranslations_FavoriteBooks_FavoriteBookId",
                    column: x => x.FavoriteBookId,
                    principalTable: "FavoriteBooks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FavoriteBookTranslations_SupportedLanguages_SupportedLangua~",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FavoriteBookTranslations_FavoriteBookId_SupportedLanguageId",
            table: "FavoriteBookTranslations",
            columns: new[] { "FavoriteBookId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FavoriteBookTranslations_SupportedLanguageId",
            table: "FavoriteBookTranslations",
            column: "SupportedLanguageId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FavoriteBookTranslations");

        migrationBuilder.DropTable(
            name: "FavoriteBooks");

        migrationBuilder.DropColumn(
            name: "AndroidUrl",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "IosUrl",
            table: "Projects");
    }
}
