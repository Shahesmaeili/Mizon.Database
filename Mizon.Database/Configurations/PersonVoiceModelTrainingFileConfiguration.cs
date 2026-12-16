namespace Mizon.Database.Configurations;

internal sealed class PersonVoiceModelTrainingFileConfiguration : IEntityTypeConfiguration<PersonVoiceModelTrainingFile>
{
    public void Configure(EntityTypeBuilder<PersonVoiceModelTrainingFile> builder)
    {
        builder.HasOne(x => x.PersonVoiceModelVersion)
            .WithMany()
            .HasForeignKey(x => x.PersonVoiceModelVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MusicFileStem)
            .WithMany()
            .HasForeignKey(x => x.MusicFileStemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PersonVoiceModelVersionId, x.MusicFileStemId }).IsUnique();
    }
}
