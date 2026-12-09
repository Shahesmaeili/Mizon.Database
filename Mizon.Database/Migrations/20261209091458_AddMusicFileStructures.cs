using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261209091458_AddMusicFileStructures : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MusicFileStructureTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                PersianTitle = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                AccentColorHex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicFileStructureTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MusicFileStructures",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MusicFileId = table.Column<int>(type: "int", nullable: false),
                MusicFileStructureTypeId = table.Column<int>(type: "int", nullable: false),
                StartTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                EndTimeInMilliseconds = table.Column<int>(type: "int", nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicFileStructures", x => x.Id);
                table.CheckConstraint("CK_MusicFileStructures_TimeRange", "[StartTimeInMilliseconds] >= 0 AND [EndTimeInMilliseconds] > [StartTimeInMilliseconds]");
                table.ForeignKey(
                    name: "FK_MusicFileStructures_MusicFileStructureTypes_MusicFileStructureTypeId",
                    column: x => x.MusicFileStructureTypeId,
                    principalTable: "MusicFileStructureTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicFileStructures_MusicFiles_MusicFileId",
                    column: x => x.MusicFileId,
                    principalTable: "MusicFiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "MusicFileStructureTypes",
            columns: new[] { "Id", "AccentColorHex", "CreateDateTime", "PersianTitle", "PublicId", "Title", "UpdateDateTime" },
            values: new object[,]
            {
                { 1, "#8796B5", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "بازهٔ آغاز فایل", new Guid("36bcaa6b-510e-41aa-a406-7c2d82257eca"), "start", null },
                { 2, "#A692BB", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "بازهٔ انتهای فایل", new Guid("7d6deffd-eece-4b79-9c60-40550848bd5f"), "end", null },
                { 3, "#41BEEB", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "مقدمه", new Guid("2f3939d6-8ca1-46ae-b99a-1e4263186630"), "intro", null },
                { 4, "#C398F4", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "پایان‌بندی موسیقی", new Guid("11505926-d6da-4a46-98e9-8c90369df838"), "outro", null },
                { 5, "#F3B449", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "وقفهٔ موسیقایی", new Guid("ef3668e3-dc1a-4836-b521-8ffdc93e6362"), "break", null },
                { 6, "#9A83F7", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "پل", new Guid("e5671f07-9168-46dc-8b5a-c2a29a355940"), "bridge", null },
                { 7, "#55CBAA", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "بخش بی‌کلام", new Guid("44c06493-828e-4a28-9c88-316a849ae625"), "inst", null },
                { 8, "#F78066", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "تک‌نوازی", new Guid("549cb925-1497-4e16-84bb-d6d89fbdd0aa"), "solo", null },
                { 9, "#50ADFA", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "بند", new Guid("039129d3-52b5-4809-96bb-c0251736559e"), "verse", null },
                { 10, "#E770BB", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ترجیع‌بند یا کورس", new Guid("709535ba-7e5d-4c62-9af0-3c44b6c23bd7"), "chorus", null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileStructures_MusicFileId_StartTimeInMilliseconds",
            table: "MusicFileStructures",
            columns: new[] { "MusicFileId", "StartTimeInMilliseconds" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileStructures_MusicFileStructureTypeId",
            table: "MusicFileStructures",
            column: "MusicFileStructureTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileStructureTypes_PublicId",
            table: "MusicFileStructureTypes",
            column: "PublicId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileStructureTypes_Title",
            table: "MusicFileStructureTypes",
            column: "Title",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MusicFileStructures");

        migrationBuilder.DropTable(
            name: "MusicFileStructureTypes");
    }
}
