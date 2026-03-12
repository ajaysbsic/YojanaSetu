using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaSetu.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSchemeFullTextSearchIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS ix_schemes_search_tsv_fts
                ON schemes
                USING GIN (
                    to_tsvector(
                        'english',
                        coalesce(name_english, '') || ' ' ||
                        coalesce(description_english, '') || ' ' ||
                        coalesce(benefits_english, '') || ' ' ||
                        coalesce(ministry, '') || ' ' ||
                        coalesce(category, '')
                    )
                );
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_schemes_search_tsv_fts;");
        }
    }
}
