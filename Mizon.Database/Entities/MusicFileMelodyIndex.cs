namespace Mizon.Database.Entities;

public class MusicFileMelodyIndex : IEntityTable<int>, ICreate
{
    public int Id { get; set; }
    public int MusicFileId { get; set; }
    public MusicFile? MusicFile { get; set; }
    public int SourceMediaId { get; set; }
    public Media? SourceMedia { get; set; }
    public byte[] SourceSha256 { get; set; } = [];
    public int AlgorithmVersion { get; set; }
    public DateTimeOffset CreateDateTime { get; set; }
    public List<MusicFileMelodySegment> MusicFileMelodySegments { get; set; } = [];
}
