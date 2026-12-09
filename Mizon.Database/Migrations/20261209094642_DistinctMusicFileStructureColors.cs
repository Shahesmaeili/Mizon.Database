using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261209094642_DistinctMusicFileStructureColors : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 1,
            column: "AccentColorHex",
            value: "#91C83E");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 2,
            column: "AccentColorHex",
            value: "#EE4851");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 3,
            column: "AccentColorHex",
            value: "#25C3D0");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 4,
            column: "AccentColorHex",
            value: "#AD73F1");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 5,
            column: "AccentColorHex",
            value: "#F1C942");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 6,
            column: "AccentColorHex",
            value: "#8294A9");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 7,
            column: "AccentColorHex",
            value: "#20BA80");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 8,
            column: "AccentColorHex",
            value: "#F58C3D");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 9,
            column: "AccentColorHex",
            value: "#497AFA");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 10,
            column: "AccentColorHex",
            value: "#EA59B0");

        migrationBuilder.CreateIndex(
            name: "IX_MusicFileStructureTypes_AccentColorHex",
            table: "MusicFileStructureTypes",
            column: "AccentColorHex",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_MusicFileStructureTypes_AccentColorHex",
            table: "MusicFileStructureTypes");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 1,
            column: "AccentColorHex",
            value: "#8796B5");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 2,
            column: "AccentColorHex",
            value: "#A692BB");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 3,
            column: "AccentColorHex",
            value: "#41BEEB");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 4,
            column: "AccentColorHex",
            value: "#C398F4");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 5,
            column: "AccentColorHex",
            value: "#F3B449");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 6,
            column: "AccentColorHex",
            value: "#9A83F7");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 7,
            column: "AccentColorHex",
            value: "#55CBAA");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 8,
            column: "AccentColorHex",
            value: "#F78066");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 9,
            column: "AccentColorHex",
            value: "#50ADFA");

        migrationBuilder.UpdateData(
            table: "MusicFileStructureTypes",
            keyColumn: "Id",
            keyValue: 10,
            column: "AccentColorHex",
            value: "#E770BB");
    }
}
