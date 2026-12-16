namespace Mizon.Database.Entities;

public class PersonVoiceModelVersion : IEntityTable<int>, IPublicId, ICreate, IUpdate
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public int PersonVoiceModelId { get; set; }
    public PersonVoiceModel? PersonVoiceModel { get; set; }

    public int? ModelMediaId { get; set; }
    public Media? ModelMedia { get; set; }

    public int? IndexMediaId { get; set; }
    public Media? IndexMedia { get; set; }

    public int Version { get; set; }

    public DateTimeOffset CreateDateTime { get; set; }
    public DateTimeOffset? UpdateDateTime { get; set; }
}
