namespace Mizon.Database.Configurations;

internal sealed class MusicFileStructureTypeConfiguration : IEntityTypeConfiguration<MusicFileStructureType>
{
    public void Configure(EntityTypeBuilder<MusicFileStructureType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(32);
        builder.Property(x => x.PersianTitle).HasMaxLength(32);
        builder.Property(x => x.AccentColorHex).IsRequired().HasMaxLength(7);
        builder.HasIndex(x => x.Title).IsUnique();
        builder.HasIndex(x => x.AccentColorHex).IsUnique();

        builder.HasData(
            new MusicFileStructureType { Id = 1, PublicId = Guid.Parse("36bcaa6b-510e-41aa-a406-7c2d82257eca"), Title = "start", PersianTitle = "بازهٔ آغاز فایل", AccentColorHex = "#91C83E" },
            new MusicFileStructureType { Id = 2, PublicId = Guid.Parse("7d6deffd-eece-4b79-9c60-40550848bd5f"), Title = "end", PersianTitle = "بازهٔ انتهای فایل", AccentColorHex = "#EE4851" },
            new MusicFileStructureType { Id = 3, PublicId = Guid.Parse("2f3939d6-8ca1-46ae-b99a-1e4263186630"), Title = "intro", PersianTitle = "مقدمه", AccentColorHex = "#25C3D0" },
            new MusicFileStructureType { Id = 4, PublicId = Guid.Parse("11505926-d6da-4a46-98e9-8c90369df838"), Title = "outro", PersianTitle = "پایان‌بندی موسیقی", AccentColorHex = "#AD73F1" },
            new MusicFileStructureType { Id = 5, PublicId = Guid.Parse("ef3668e3-dc1a-4836-b521-8ffdc93e6362"), Title = "break", PersianTitle = "وقفهٔ موسیقایی", AccentColorHex = "#F1C942" },
            new MusicFileStructureType { Id = 6, PublicId = Guid.Parse("e5671f07-9168-46dc-8b5a-c2a29a355940"), Title = "bridge", PersianTitle = "پل", AccentColorHex = "#8294A9" },
            new MusicFileStructureType { Id = 7, PublicId = Guid.Parse("44c06493-828e-4a28-9c88-316a849ae625"), Title = "inst", PersianTitle = "بخش بی‌کلام", AccentColorHex = "#20BA80" },
            new MusicFileStructureType { Id = 8, PublicId = Guid.Parse("549cb925-1497-4e16-84bb-d6d89fbdd0aa"), Title = "solo", PersianTitle = "تک‌نوازی", AccentColorHex = "#F58C3D" },
            new MusicFileStructureType { Id = 9, PublicId = Guid.Parse("039129d3-52b5-4809-96bb-c0251736559e"), Title = "verse", PersianTitle = "بند", AccentColorHex = "#497AFA" },
            new MusicFileStructureType { Id = 10, PublicId = Guid.Parse("709535ba-7e5d-4c62-9af0-3c44b6c23bd7"), Title = "chorus", PersianTitle = "ترجیع‌بند یا کورس", AccentColorHex = "#EA59B0" });
    }
}
