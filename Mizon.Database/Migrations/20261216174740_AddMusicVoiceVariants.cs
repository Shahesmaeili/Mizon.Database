using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mizon.Database.Migrations;

/// <inheritdoc />
public partial class _20261216174740_AddMusicVoiceVariants : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MusicVoiceVariantStatusTypes",
            columns: table => new
            {
                Id = table.Column<byte>(type: "tinyint", nullable: false),
                PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                PersianTitle = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicVoiceVariantStatusTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PersonVoiceModels",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PersonId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PersonVoiceModels", x => x.Id);
                table.ForeignKey(
                    name: "FK_PersonVoiceModels_Persons_PersonId",
                    column: x => x.PersonId,
                    principalTable: "Persons",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PersonVoiceModelVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PersonVoiceModelId = table.Column<int>(type: "int", nullable: false),
                ModelMediaId = table.Column<int>(type: "int", nullable: true),
                IndexMediaId = table.Column<int>(type: "int", nullable: true),
                Version = table.Column<int>(type: "int", nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PersonVoiceModelVersions", x => x.Id);
                table.CheckConstraint("CK_PersonVoiceModelVersions_Version", "[Version] > 0");
                table.ForeignKey(
                    name: "FK_PersonVoiceModelVersions_Medias_IndexMediaId",
                    column: x => x.IndexMediaId,
                    principalTable: "Medias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PersonVoiceModelVersions_Medias_ModelMediaId",
                    column: x => x.ModelMediaId,
                    principalTable: "Medias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PersonVoiceModelVersions_PersonVoiceModels_PersonVoiceModelId",
                    column: x => x.PersonVoiceModelId,
                    principalTable: "PersonVoiceModels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MusicVoiceVariants",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MusicId = table.Column<int>(type: "int", nullable: false),
                PersonVoiceModelVersionId = table.Column<int>(type: "int", nullable: false),
                SourceVocalMusicFileStemId = table.Column<int>(type: "int", nullable: false),
                SourceInstrumentalMusicFileStemId = table.Column<int>(type: "int", nullable: false),
                MusicFileId = table.Column<int>(type: "int", nullable: true),
                MusicVoiceVariantStatusTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MusicVoiceVariants", x => x.Id);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_MusicFileStems_SourceInstrumentalMusicFileStemId",
                    column: x => x.SourceInstrumentalMusicFileStemId,
                    principalTable: "MusicFileStems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_MusicFileStems_SourceVocalMusicFileStemId",
                    column: x => x.SourceVocalMusicFileStemId,
                    principalTable: "MusicFileStems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_MusicFiles_MusicFileId",
                    column: x => x.MusicFileId,
                    principalTable: "MusicFiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_MusicVoiceVariantStatusTypes_MusicVoiceVariantStatusTypeId",
                    column: x => x.MusicVoiceVariantStatusTypeId,
                    principalTable: "MusicVoiceVariantStatusTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_Musics_MusicId",
                    column: x => x.MusicId,
                    principalTable: "Musics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MusicVoiceVariants_PersonVoiceModelVersions_PersonVoiceModelVersionId",
                    column: x => x.PersonVoiceModelVersionId,
                    principalTable: "PersonVoiceModelVersions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PersonVoiceModelTrainingFiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PersonVoiceModelVersionId = table.Column<int>(type: "int", nullable: false),
                MusicFileStemId = table.Column<int>(type: "int", nullable: false),
                CreateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdateDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PersonVoiceModelTrainingFiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_PersonVoiceModelTrainingFiles_MusicFileStems_MusicFileStemId",
                    column: x => x.MusicFileStemId,
                    principalTable: "MusicFileStems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PersonVoiceModelTrainingFiles_PersonVoiceModelVersions_PersonVoiceModelVersionId",
                    column: x => x.PersonVoiceModelVersionId,
                    principalTable: "PersonVoiceModelVersions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "MusicVoiceVariantStatusTypes",
            columns: new[] { "Id", "CreateDateTime", "PersianTitle", "PublicId", "Title", "UpdateDateTime" },
            values: new object[,]
            {
                { (byte)1, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "در صف", new Guid("73a9a62f-a4f8-44b7-9e72-58d213de7eb5"), "Pending", null },
                { (byte)2, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "در حال تبدیل", new Guid("e79b7723-a0e7-45e8-a966-80df9742e2ec"), "Processing", null },
                { (byte)3, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "آماده", new Guid("37bf66c1-a308-4804-a8d3-e6966aee6c05"), "Ready", null },
                { (byte)4, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ناموفق", new Guid("be5eaa26-8c47-4a63-83ab-db027a913a56"), "Failed", null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_MusicFileId",
            table: "MusicVoiceVariants",
            column: "MusicFileId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_MusicId_PersonVoiceModelVersionId",
            table: "MusicVoiceVariants",
            columns: new[] { "MusicId", "PersonVoiceModelVersionId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_MusicVoiceVariantStatusTypeId",
            table: "MusicVoiceVariants",
            column: "MusicVoiceVariantStatusTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_PersonVoiceModelVersionId",
            table: "MusicVoiceVariants",
            column: "PersonVoiceModelVersionId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_PublicId",
            table: "MusicVoiceVariants",
            column: "PublicId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_SourceInstrumentalMusicFileStemId",
            table: "MusicVoiceVariants",
            column: "SourceInstrumentalMusicFileStemId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariants_SourceVocalMusicFileStemId",
            table: "MusicVoiceVariants",
            column: "SourceVocalMusicFileStemId");

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariantStatusTypes_PublicId",
            table: "MusicVoiceVariantStatusTypes",
            column: "PublicId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MusicVoiceVariantStatusTypes_Title",
            table: "MusicVoiceVariantStatusTypes",
            column: "Title",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModels_PersonId_Name",
            table: "PersonVoiceModels",
            columns: new[] { "PersonId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModels_PublicId",
            table: "PersonVoiceModels",
            column: "PublicId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelTrainingFiles_MusicFileStemId",
            table: "PersonVoiceModelTrainingFiles",
            column: "MusicFileStemId");

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelTrainingFiles_PersonVoiceModelVersionId_MusicFileStemId",
            table: "PersonVoiceModelTrainingFiles",
            columns: new[] { "PersonVoiceModelVersionId", "MusicFileStemId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelVersions_IndexMediaId",
            table: "PersonVoiceModelVersions",
            column: "IndexMediaId");

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelVersions_ModelMediaId",
            table: "PersonVoiceModelVersions",
            column: "ModelMediaId");

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelVersions_PersonVoiceModelId_Version",
            table: "PersonVoiceModelVersions",
            columns: new[] { "PersonVoiceModelId", "Version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PersonVoiceModelVersions_PublicId",
            table: "PersonVoiceModelVersions",
            column: "PublicId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MusicVoiceVariants");

        migrationBuilder.DropTable(
            name: "PersonVoiceModelTrainingFiles");

        migrationBuilder.DropTable(
            name: "MusicVoiceVariantStatusTypes");

        migrationBuilder.DropTable(
            name: "PersonVoiceModelVersions");

        migrationBuilder.DropTable(
            name: "PersonVoiceModels");
    }
}
