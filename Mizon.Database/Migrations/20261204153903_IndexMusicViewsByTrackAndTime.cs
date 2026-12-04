using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261204153903_IndexMusicViewsByTrackAndTime : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_MusicViews_MusicId",
            table: "MusicViews");

        migrationBuilder.CreateIndex(
            name: "IX_MusicViews_MusicId_CreateDateTime",
            table: "MusicViews",
            columns: new[] { "MusicId", "CreateDateTime" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_MusicViews_MusicId_CreateDateTime",
            table: "MusicViews");

        migrationBuilder.CreateIndex(
            name: "IX_MusicViews_MusicId",
            table: "MusicViews",
            column: "MusicId");
    }
}
