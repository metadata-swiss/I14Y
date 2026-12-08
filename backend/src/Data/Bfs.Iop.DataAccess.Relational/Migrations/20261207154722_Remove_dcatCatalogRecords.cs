using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bfs.Iop.DataAccess.Relational.Migrations
{
    /// <inheritdoc />
    public partial class Remove_dcatCatalogRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dcat_catalog_resource",
                schema: "data");

            migrationBuilder.DropTable(
                name: "dcat_catalog_theme",
                schema: "data");

            migrationBuilder.DropTable(
                name: "dcat_catalog_record",
                schema: "data");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dcat_catalog_record",
                schema: "data",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dcat_catalog_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    creation_type = table.Column<int>(type: "integer", nullable: true),
                    modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dcat_catalog_record", x => x.id);
                    table.ForeignKey(
                        name: "fk_dcat_catalog_record_dcat_catalog_dcat_catalog_id",
                        column: x => x.dcat_catalog_id,
                        principalSchema: "data",
                        principalTable: "dcat_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dcat_catalog_resource",
                schema: "data",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dcat_catalog_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    creation_type = table.Column<int>(type: "integer", nullable: true),
                    modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dcat_catalog_resource", x => x.id);
                    table.ForeignKey(
                        name: "fk_dcat_catalog_resource_dcat_catalog_record_dcat_catalog_reco~",
                        column: x => x.dcat_catalog_record_id,
                        principalSchema: "data",
                        principalTable: "dcat_catalog_record",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dcat_catalog_theme",
                schema: "data",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dcat_catalog_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    creation_type = table.Column<int>(type: "integer", nullable: true),
                    modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    theme_taxonomy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dcat_catalog_theme", x => x.id);
                    table.ForeignKey(
                        name: "fk_dcat_catalog_theme_dcat_catalog_record_dcat_catalog_record_~",
                        column: x => x.dcat_catalog_record_id,
                        principalSchema: "data",
                        principalTable: "dcat_catalog_record",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_record_dcat_catalog_id",
                schema: "data",
                table: "dcat_catalog_record",
                column: "dcat_catalog_id");

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_resource_dcat_catalog_record_id",
                schema: "data",
                table: "dcat_catalog_resource",
                column: "dcat_catalog_record_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_resource_resource_id_resource_type",
                schema: "data",
                table: "dcat_catalog_resource",
                columns: new[] { "resource_id", "resource_type" });

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_theme_dcat_catalog_record_id",
                schema: "data",
                table: "dcat_catalog_theme",
                column: "dcat_catalog_record_id");
        }
    }
}
