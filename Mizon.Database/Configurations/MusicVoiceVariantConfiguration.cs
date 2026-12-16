namespace Mizon.Database.Configurations;

internal sealed class MusicVoiceVariantConfiguration : IEntityTypeConfiguration<MusicVoiceVariant>
{
    public void Configure(EntityTypeBuilder<MusicVoiceVariant> builder)
    {
        builder.HasOne(x => x.Music)
            .WithMany()
            .HasForeignKey(x => x.MusicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PersonVoiceModelVersion)
            .WithMany()
            .HasForeignKey(x => x.PersonVoiceModelVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SourceVocalMusicFileStem)
            .WithMany()
            .HasForeignKey(x => x.SourceVocalMusicFileStemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SourceInstrumentalMusicFileStem)
            .WithMany()
            .HasForeignKey(x => x.SourceInstrumentalMusicFileStemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MusicFile)
            .WithMany()
            .HasForeignKey(x => x.MusicFileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MusicVoiceVariantStatusType)
            .WithMany()
            .HasForeignKey(x => x.MusicVoiceVariantStatusTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.MusicId, x.PersonVoiceModelVersionId }).IsUnique();

        builder.HasIndex(x => x.PublicId).IsUnique();
    }
}
