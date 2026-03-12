using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaSetu.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIngestionRunObservability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ingestion_run_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    job_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_success = table.Column<bool>(type: "boolean", nullable: false),
                    fetched_count = table.Column<int>(type: "integer", nullable: false),
                    inserted_count = table.Column<int>(type: "integer", nullable: false),
                    updated_count = table.Column<int>(type: "integer", nullable: false),
                    unchanged_count = table.Column<int>(type: "integer", nullable: false),
                    schema_changed = table.Column<bool>(type: "boolean", nullable: false),
                    schema_fingerprint = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    content_drift_detected = table.Column<bool>(type: "boolean", nullable: false),
                    content_diff_summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    failure_reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ingestion_run_logs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_run_logs_is_success_created_at",
                table: "ingestion_run_logs",
                columns: new[] { "is_success", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_run_logs_job_name_created_at",
                table: "ingestion_run_logs",
                columns: new[] { "job_name", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_run_logs_source_created_at",
                table: "ingestion_run_logs",
                columns: new[] { "source", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ingestion_run_logs");
        }
    }
}
