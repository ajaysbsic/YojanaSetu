using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaSetu.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "schemes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name_english = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    name_hindi = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    description_english = table.Column<string>(type: "text", nullable: false),
                    description_hindi = table.Column<string>(type: "text", nullable: true),
                    benefits_english = table.Column<string>(type: "text", nullable: false),
                    benefits_hindi = table.Column<string>(type: "text", nullable: true),
                    min_age = table.Column<int>(type: "integer", nullable: false),
                    max_age = table.Column<int>(type: "integer", nullable: false),
                    min_income = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    max_income = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    gender = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_farmer = table.Column<bool>(type: "boolean", nullable: false),
                    is_student = table.Column<bool>(type: "boolean", nullable: false),
                    is_disabled = table.Column<bool>(type: "boolean", nullable: false),
                    is_business_owner = table.Column<bool>(type: "boolean", nullable: false),
                    state = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apply_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_schemes", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_schemes_name_english",
                table: "schemes",
                column: "name_english");

            migrationBuilder.CreateIndex(
                name: "ix_schemes_state_category_gender",
                table: "schemes",
                columns: new[] { "state", "category", "gender" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "schemes");
        }
    }
}
