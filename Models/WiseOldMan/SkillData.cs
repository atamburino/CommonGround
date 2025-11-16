namespace csharp.Models.WiseOldMan;

public class SkillData
{
    public string Metric { get; set; } = string.Empty;
    public long Experience { get; set; }
    public int Rank { get; set; }
    public int Level { get; set; }
    public double Ehp { get; set; } // Efficient Hours Played
}
