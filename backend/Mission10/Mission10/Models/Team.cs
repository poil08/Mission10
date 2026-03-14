namespace Mission10.Models;

// Model representing a bowling team from the database.
// Each team can have multiple bowlers associated with it.
// This class allows Entity Framework to link bowlers to teams.
public class Team
{
    public int TeamId { get; set; }

    public string TeamName { get; set; } = "";

    public List<Bowler> Bowlers { get; set; } = new();
}