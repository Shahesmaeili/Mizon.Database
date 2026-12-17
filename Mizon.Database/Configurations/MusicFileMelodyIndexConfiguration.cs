namespace Mizon.Database.Configurations;

internal sealed class MusicFileMelodyIndexConfiguration : IEntityTypeConfiguration<MusicFileMelodyIndex>
{
    public void Configure(EntityTypeBuilder<MusicFileMelodyIndex> builder)
    {
        builder.HasOne(x => x.MusicFile).WithMany().HasForeignKey(x => x.MusicFileId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SourceMedia).WithMany().HasForeignKey(x => x.SourceMediaId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.SourceSha256).HasMaxLength(32).IsFixedLength();
        builder.HasIndex(x => new { x.MusicFileId, x.AlgorithmVersion }).IsUnique();
    }
}

internal sealed class MusicFileMelodySegmentConfiguration : IEntityTypeConfiguration<MusicFileMelodySegment>
{
    public void Configure(EntityTypeBuilder<MusicFileMelodySegment> builder)
    {
        builder.HasOne(x => x.MusicFileMelodyIndex).WithMany(x => x.MusicFileMelodySegments)
            .HasForeignKey(x => x.MusicFileMelodyIndexId);
        builder.HasIndex(x => new { x.MusicFileMelodyIndexId, x.StartTimeInMilliseconds }).IsUnique();
        builder.Property(x => x.PitchFrames).HasMaxLength(2048);
        builder.ToTable(table => table.HasCheckConstraint("CK_MusicFileMelodySegments_TimeRange",
            "[StartTimeInMilliseconds] >= 0 AND [EndTimeInMilliseconds] > [StartTimeInMilliseconds]"));
    }
}

internal sealed class MusicFileMelodyHashConfiguration : IEntityTypeConfiguration<MusicFileMelodyHash>
{
    public void Configure(EntityTypeBuilder<MusicFileMelodyHash> builder)
    {
        builder.HasOne(x => x.MusicFileMelodySegment).WithMany(x => x.MusicFileMelodyHashes)
            .HasForeignKey(x => x.MusicFileMelodySegmentId);
        builder.HasKey(x => new { x.MusicFileMelodySegmentId, x.Hash, x.OffsetInMilliseconds });
        builder.HasIndex(x => x.Hash)
            .IncludeProperties(x => new { x.MusicFileMelodySegmentId, x.OffsetInMilliseconds });
        builder.ToTable(table => table.HasCheckConstraint("CK_MusicFileMelodyHashes_Offset",
            "[OffsetInMilliseconds] >= 0"));
    }
}
