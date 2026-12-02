using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bfs.Iop.DataAccess.Relational.Migrations
{
    /// <inheritdoc />
    public partial class Create_DcatCatalogDataset_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dcat_catalog_dataset",
                schema: "data",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dcat_catalog_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dataset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    creation_type = table.Column<int>(type: "integer", nullable: true),
                    modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dcat_catalog_dataset", x => x.id);
                    table.ForeignKey(
                        name: "fk_dcat_catalog_dataset_dataset_dataset_id",
                        column: x => x.dataset_id,
                        principalSchema: "data",
                        principalTable: "dataset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_dcat_catalog_dataset_dcat_catalog_dcat_catalog_id",
                        column: x => x.dcat_catalog_id,
                        principalSchema: "data",
                        principalTable: "dcat_catalog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_dataset_dataset_id",
                schema: "data",
                table: "dcat_catalog_dataset",
                column: "dataset_id");

            migrationBuilder.CreateIndex(
                name: "ix_dcat_catalog_dataset_dcat_catalog_id_dataset_id",
                schema: "data",
                table: "dcat_catalog_dataset",
                columns: new[] { "dcat_catalog_id", "dataset_id" },
                unique: true);

            migrationBuilder.Sql(@"
                CREATE EXTENSION IF NOT EXISTS pgcrypto;

                INSERT INTO data.dcat_catalog_dataset (id, dcat_catalog_id, dataset_id, created_at)
                SELECT gen_random_uuid(), r.dcat_catalog_id, res.resource_id, r.created_at
                FROM data.dcat_catalog_resource res
                INNER JOIN data.dcat_catalog_record r ON r.id = res.dcat_catalog_record_id
                INNER JOIN data.dataset d ON d.id = res.resource_id
                WHERE res.resource_type = 'Dataset'
                ON CONFLICT (dcat_catalog_id, dataset_id) DO NOTHING;
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dcat_catalog_dataset",
                schema: "data");
        }
    }
}
