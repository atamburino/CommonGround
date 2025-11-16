namespace csharp.Models.WiseOldMan;

public class Snapshot
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ImportedAt { get; set; }
    public SnapshotData Data { get; set; } = new SnapshotData();
}
