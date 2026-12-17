namespace Mizon.Database.Entities;

public class MusicFileMelodyHash
{
    public long MusicFileMelodySegmentId { get; set; }
    public MusicFileMelodySegment? MusicFileMelodySegment { get; set; }
    public int Hash { get; set; }
    public int OffsetInMilliseconds { get; set; }
}
