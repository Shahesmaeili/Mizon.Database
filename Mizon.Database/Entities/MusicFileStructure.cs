namespace Mizon.Database.Entities;

public class MusicFileStructure : IEntityTable<int>, ICreate, IUpdate
{
    public int Id { get; set; }
    public int MusicFileId { get; set; }
    public MusicFile? MusicFile { get; set; }

    public int MusicFileStructureTypeId { get; set; }
    public MusicFileStructureType? MusicFileStructureType { get; set; }

    public int StartTimeInMilliseconds { get; set; }
    public int EndTimeInMilliseconds { get; set; }
    public DateTimeOffset CreateDateTime { get; set; }
    public DateTimeOffset? UpdateDateTime { get; set; }
}
