using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261217091300_AddMusicFileMelodySearch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MusicFileMelodyIndexes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MusicFileId = table.Column<int>(type: "int", nullable: false),
                SourceMediaId = table.Column<int>(type: "int", nullable: false),
                SourceSha256 = table.Column<byte[]>(type: "binary(32)", fixedLength: true, maxLength: 32, nullable: false),
                AlgorithmVersion = table.Column<int>(type: "int", nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicFileMelodyIndexes", x => x.Id);
                table.ForeignKey(
                    name: "FK_MusicFileMelodyIndexes_Medias_SourceMediaId",
                    column: x => x.SourceMediaId,
                    principalTable: "Medias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicFileMelodyIndexes_MusicFiles_MusicFileId",
                    column: x => x.MusicFileId,
                    principalTable: "MusicFiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MusicFileMelodySegments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MusicFileMelodyIndexId = table.Column<int>(type: "int", nullable: false),
                StartTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                EndTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                PitchFrames = table.Column<byte[]>(type: "varbinary(2048)", maxLength: 2048, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicFileMelodySegments", x => x.Id);
                table.CheckConstraint("CK_MusicFileMelodySegments_TimeRange", "[StartTimeInMilliseconds] >= 0 AND [EndTimeInMilliseconds] > [StartTimeInMilliseconds]");
                table.ForeignKey(
                    name: "FK_MusicFileMelodySegments_MusicFileMelodyIndexes_MusicFileMelodyIndexId",
                    column: x => x.MusicFileMelodyIndexId,
                    principalTable: "MusicFileMelodyIndexes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MusicFileMelodyHashes",
            columns: table => new
            {
                MusicFileMelodySegmentId = table.Column<long>(type: "bigint", nullable: false),
                Hash = table.Column<int>(type: "int", nullable: false),
                OffsetInMilliseconds = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicFileMelodyHashes", x => new { x.MusicFileMelodySegmentId, x.Hash, x.OffsetInMilliseconds });
                table.CheckConstraint("CK_MusicFileMelodyHashes_Offset", "[OffsetInMilliseconds] >= 0");
                table.ForeignKey(
                    name: "FK_MusicFileMelodyHashes_MusicFileMelodySegments_MusicFileMelodySegmentId",
                    column: x => x.MusicFileMelodySegmentId,
                    principalTable: "MusicFileMelodySegments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileMelodyHashes_Hash",
            table: "MusicFileMelodyHashes",
            column: "Hash")
            .Annotation("SqlServer:Include", new[] { "MusicFileMelodySegmentId", "OffsetInMilliseconds" });

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileMelodyIndexes_MusicFileId_AlgorithmVersion",
            table: "MusicFileMelodyIndexes",
            columns: new[] { "MusicFileId", "AlgorithmVersion" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileMelodyIndexes_SourceMediaId",
            table: "MusicFileMelodyIndexes",
            column: "SourceMediaId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileMelodySegments_MusicFileMelodyIndexId_StartTimeInMilliseconds",
            table: "MusicFileMelodySegments",
            columns: new[] { "MusicFileMelodyIndexId", "StartTimeInMilliseconds" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MusicFileMelodyHashes");

        migrationBuilder.DropTable(
            name: "MusicFileMelodySegments");

        migrationBuilder.DropTable(
            name: "MusicFileMelodyIndexes");
    }
}
