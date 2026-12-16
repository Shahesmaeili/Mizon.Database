namespace Mizon.Database.Entities;

public class PersonVoiceModelTrainingFile : IEntityTable<int>, ICreate, IUpdate
{
    public int Id { get; set; }
    public int PersonVoiceModelVersionId { get; set; }
    public PersonVoiceModelVersion? PersonVoiceModelVersion { get; set; }

    public int MusicFileStemId { get; set; }
    public MusicFileStem? MusicFileStem { get; set; }

    public DateTimeOffset CreateDateTime { get; set; }
    public DateTimeOffset? UpdateDateTime { get; set; }
}
