namespace csharp.Models.WiseOldMan;

public class Membership
{
    public int PlayerId { get; set; }
    public int GroupId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Player Player { get; set; } = new Player();
}
