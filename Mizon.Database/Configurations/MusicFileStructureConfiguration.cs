namespace Mizon.Database.Configurations;

internal sealed class MusicFileStructureConfiguration : IEntityTypeConfiguration<MusicFileStructure>
{
    public void Configure(EntityTypeBuilder<MusicFileStructure> builder)
    {
        builder.HasOne(x => x.MusicFile)
            .WithMany(x => x.MusicFileStructures)
            .HasForeignKey(x => x.MusicFileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MusicFileStructureType)
            .WithMany(x => x.MusicFileStructures)
            .HasForeignKey(x => x.MusicFileStructureTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.MusicFileId, x.StartTimeInMilliseconds }).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint(
            "CK_MusicFileStructures_TimeRange",
            "[StartTimeInMilliseconds] >= 0 AND [EndTimeInMilliseconds] > [StartTimeInMilliseconds]"));
    }
}
