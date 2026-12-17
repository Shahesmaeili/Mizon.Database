namespace Mizon.Database.Entities;

public class MusicFileMelodySegment : IEntityTable<long>
{
    public long Id { get; set; }
    public int MusicFileMelodyIndexId { get; set; }
    public MusicFileMelodyIndex? MusicFileMelodyIndex { get; set; }
    public int StartTimeInMilliseconds { get; set; }
    public int EndTimeInMilliseconds { get; set; }
    public byte[] PitchFrames { get; set; } = [];
    public List<MusicFileMelodyHash> MusicFileMelodyHashes { get; set; } = [];
}
