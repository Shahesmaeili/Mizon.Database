namespace Mizon.Database.Configurations;

internal sealed class PersonVoiceModelConfiguration : IEntityTypeConfiguration<PersonVoiceModel>
{
    public void Configure(EntityTypeBuilder<PersonVoiceModel> builder)
    {
        builder.HasOne(x => x.Person)
            .WithMany()
            .HasForeignKey(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PersonId, x.Name }).IsUnique();

        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.Name).HasMaxLength(100);
    }
}
