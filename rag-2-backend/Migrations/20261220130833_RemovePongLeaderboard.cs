using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace rag_2_backend.Migrations
{
    /// <inheritdoc />
    public partial class RemovePongLeaderboard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Pong is PvP with two scores, so it has no single leaderboard score.
            migrationBuilder.Sql(
                "DELETE FROM public.game_score_config_table c " +
                "USING public.game_table g " +
                "WHERE c.\"GameId\" = g.\"Id\" AND lower(g.\"Name\") = 'pong';"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT INTO public.game_score_config_table (\"GameId\", \"ScoreType\") " +
                "SELECT g.\"Id\", 0 FROM public.game_table g " +
                "WHERE lower(g.\"Name\") = 'pong' " +
                "AND NOT EXISTS (SELECT 1 FROM public.game_score_config_table c WHERE c.\"GameId\" = g.\"Id\");"
            );
        }
    }
}
