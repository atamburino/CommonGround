namespace csharp.Models.WiseOldMan;

public class Record
{
    public int PlayerId { get; set; }
    public string Period { get; set; } = string.Empty;
    public string Metric { get; set; } = string.Empty;
    public long Value { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Player Player { get; set; } = new Player();
}
