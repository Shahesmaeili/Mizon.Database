namespace Mizon.Database.Entities;

public class MusicVoiceVariant : IEntityTable<int>, IPublicId, ICreate, IUpdate
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public int MusicId { get; set; }
    public Music? Music { get; set; }

    public int PersonVoiceModelVersionId { get; set; }
    public PersonVoiceModelVersion? PersonVoiceModelVersion { get; set; }

    public int SourceVocalMusicFileStemId { get; set; }
    public MusicFileStem? SourceVocalMusicFileStem { get; set; }

    public int SourceInstrumentalMusicFileStemId { get; set; }
    public MusicFileStem? SourceInstrumentalMusicFileStem { get; set; }

    public int? MusicFileId { get; set; }
    public MusicFile? MusicFile { get; set; }

    public byte MusicVoiceVariantStatusTypeId { get; set; }
    public MusicVoiceVariantStatusType? MusicVoiceVariantStatusType { get; set; }

    public DateTimeOffset CreateDateTime { get; set; }
    public DateTimeOffset? UpdateDateTime { get; set; }
}
