namespace Mizon.Database.Configurations;

internal sealed class MusicVoiceVariantStatusTypeConfiguration : IEntityTypeConfiguration<MusicVoiceVariantStatusType>
{
    public void Configure(EntityTypeBuilder<MusicVoiceVariantStatusType> builder)
    {
        builder.HasIndex(x => x.PublicId).IsUnique();

        builder.Property(x => x.Title).HasMaxLength(40);
        builder.Property(x => x.PersianTitle).HasMaxLength(40);
        builder.HasIndex(x => x.Title).IsUnique();
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasData(
            new MusicVoiceVariantStatusType { Id = 1, PublicId = Guid.Parse("73a9a62f-a4f8-44b7-9e72-58d213de7eb5"), Title = "Pending", PersianTitle = "در صف" },
            new MusicVoiceVariantStatusType { Id = 2, PublicId = Guid.Parse("e79b7723-a0e7-45e8-a966-80df9742e2ec"), Title = "Processing", PersianTitle = "در حال تبدیل" },
            new MusicVoiceVariantStatusType { Id = 3, PublicId = Guid.Parse("37bf66c1-a308-4804-a8d3-e6966aee6c05"), Title = "Ready", PersianTitle = "آماده" },
            new MusicVoiceVariantStatusType { Id = 4, PublicId = Guid.Parse("be5eaa26-8c47-4a63-83ab-db027a913a56"), Title = "Failed", PersianTitle = "ناموفق" });
    }
}
