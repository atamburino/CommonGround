namespace csharp.Models.WiseOldMan;

public class SnapshotData
{
    public SkillsData Skills { get; set; } = new SkillsData();
}

public class SkillsData
{
    public SkillData Overall { get; set; } = new SkillData();
    public SkillData Attack { get; set; } = new SkillData();
    public SkillData Defence { get; set; } = new SkillData();
    public SkillData Strength { get; set; } = new SkillData();
    public SkillData Hitpoints { get; set; } = new SkillData();
    public SkillData Ranged { get; set; } = new SkillData();
    public SkillData Prayer { get; set; } = new SkillData();
    public SkillData Magic { get; set; } = new SkillData();
    public SkillData Cooking { get; set; } = new SkillData();
    public SkillData Woodcutting { get; set; } = new SkillData();
    public SkillData Fletching { get; set; } = new SkillData();
    public SkillData Fishing { get; set; } = new SkillData();
    public SkillData Firemaking { get; set; } = new SkillData();
    public SkillData Crafting { get; set; } = new SkillData();
    public SkillData Smithing { get; set; } = new SkillData();
    public SkillData Mining { get; set; } = new SkillData();
    public SkillData Herblore { get; set; } = new SkillData();
    public SkillData Agility { get; set; } = new SkillData();
    public SkillData Thieving { get; set; } = new SkillData();
    public SkillData Slayer { get; set; } = new SkillData();
    public SkillData Farming { get; set; } = new SkillData();
    public SkillData Runecrafting { get; set; } = new SkillData();
    public SkillData Hunter { get; set; } = new SkillData();
    public SkillData Construction { get; set; } = new SkillData();
    public SkillData Sailing { get; set; } = new SkillData();
}
