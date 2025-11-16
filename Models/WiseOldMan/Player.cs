namespace csharp.Models.WiseOldMan;

public class Player
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "regular", "ironman", etc.
    public string Build { get; set; } = string.Empty; // "main", "1def", "zerker", etc.
    public string Status { get; set; } = string.Empty;
    public string? Country { get; set; }
    public bool Patron { get; set; }
    public long Exp { get; set; }
    public double Ehp { get; set; }
    public double Ehb { get; set; }
    public double Ttm { get; set; } // Time to Max
    public double Tt200m { get; set; } // Time to 200m all
    public DateTime? RegisteredAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastChangedAt { get; set; }
    public DateTime? LastImportedAt { get; set; }
    public int CombatLevel { get; set; }
    public Snapshot? LatestSnapshot { get; set; }
}
