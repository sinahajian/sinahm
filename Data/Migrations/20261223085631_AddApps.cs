using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations;

/// <inheritdoc />
public partial class _20261223085631_AddApps : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Apps",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Platform = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                AppIdentifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                LatestVersionCode = table.Column<long>(type: "bigint", nullable: false),
                MinimumSupportedVersionCode = table.Column<long>(type: "bigint", nullable: false),
                UpdateMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                StoreUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Apps", x => x.Id);
                table.CheckConstraint("CK_Apps_Platform", "\"Platform\" IN ('Android', 'iOS')");
                table.CheckConstraint("CK_Apps_Versions", "\"MinimumSupportedVersionCode\" > 0 AND \"LatestVersionCode\" >= \"MinimumSupportedVersionCode\"");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Apps_AppIdentifier_Platform",
            table: "Apps",
            columns: new[] { "AppIdentifier", "Platform" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Apps");
    }
}
