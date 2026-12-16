namespace Mizon.Database.Entities;

public class PersonVoiceModel : IEntityTable<int>, IPublicId, ICreate, IUpdate
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public int PersonId { get; set; }
    public Person? Person { get; set; }

    public string Name { get; set; } = null!;

    public DateTimeOffset CreateDateTime { get; set; }
    public DateTimeOffset? UpdateDateTime { get; set; }
}
