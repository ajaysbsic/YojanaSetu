using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaSetu.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSchemeViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "scheme_views",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheme_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    count = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scheme_views", x => x.id);
                    table.ForeignKey(
                        name: "fk_scheme_views_schemes_scheme_id",
                        column: x => x.scheme_id,
                        principalTable: "schemes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_scheme_views_date",
                table: "scheme_views",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_views_scheme_id",
                table: "scheme_views",
                column: "scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_scheme_views_scheme_id_date",
                table: "scheme_views",
                columns: new[] { "scheme_id", "date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "scheme_views");
        }
    }
}
