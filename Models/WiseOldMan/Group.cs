namespace csharp.Models.WiseOldMan;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ClanChat { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Homeworld { get; set; }
    public bool Verified { get; set; }
    public bool Patron { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int MemberCount { get; set; }
    public List<Membership> Memberships { get; set; } = new List<Membership>();
}
