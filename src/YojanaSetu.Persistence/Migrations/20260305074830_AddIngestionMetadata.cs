using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaSetu.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIngestionMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "eligibility_english",
                table: "schemes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "eligibility_hindi",
                table: "schemes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_synced_at",
                table: "schemes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "ministry",
                table: "schemes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "scheme_source_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    source_url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    source_identifier = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    raw_category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    raw_state = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    raw_ministry = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    last_synced_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_source_records", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_source_records_schemes_scheme_id",
                        column: x => x.scheme_id,
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_schemes_category",
                table: "schemes",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "ix_schemes_ministry",
                table: "schemes",
                column: "ministry");

            migrationBuilder.CreateIndex(
                name: "ix_schemes_state",
                table: "schemes",
                column: "state");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_source_records_scheme_id",
                table: "scheme_source_records",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_source_records_source",
                table: "scheme_source_records",
                column: "source");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_source_records_source_source_url",
                table: "scheme_source_records",
                columns: new[] { "source", "source_url" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "scheme_source_records");

            migrationBuilder.DropIndex(
                name: "ix_schemes_category",
                table: "schemes");

            migrationBuilder.DropIndex(
                name: "ix_schemes_ministry",
                table: "schemes");

            migrationBuilder.DropIndex(
                name: "ix_schemes_state",
                table: "schemes");

            migrationBuilder.DropColumn(
                name: "eligibility_english",
                table: "schemes");

            migrationBuilder.DropColumn(
                name: "eligibility_hindi",
                table: "schemes");

            migrationBuilder.DropColumn(
                name: "last_synced_at",
                table: "schemes");

            migrationBuilder.DropColumn(
                name: "ministry",
                table: "schemes");
        }
    }
}
