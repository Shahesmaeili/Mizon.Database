namespace Mizon.Database.Configurations;

internal sealed class PersonVoiceModelVersionConfiguration : IEntityTypeConfiguration<PersonVoiceModelVersion>
{
    public void Configure(EntityTypeBuilder<PersonVoiceModelVersion> builder)
    {
        builder.HasOne(x => x.PersonVoiceModel)
            .WithMany()
            .HasForeignKey(x => x.PersonVoiceModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ModelMedia)
            .WithMany()
            .HasForeignKey(x => x.ModelMediaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.IndexMedia)
            .WithMany()
            .HasForeignKey(x => x.IndexMediaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PersonVoiceModelId, x.Version }).IsUnique();

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.ToTable(table => table.HasCheckConstraint("CK_PersonVoiceModelVersions_Version", "[Version] > 0"));
    }
}
