namespace Mission10.Models;

// Model representing a bowler from the Bowling League database.
// This class maps to the Bowlers table and contains information
// about each bowler including their name, address, phone number,
// and the team they belong to.
public class Bowler
{
    public int BowlerId { get; set; }

    public string BowlerFirstName { get; set; } = "";
    public string? BowlerMiddleInit { get; set; }
    public string BowlerLastName { get; set; } = "";

    public string BowlerAddress { get; set; } = "";
    public string BowlerCity { get; set; } = "";
    public string BowlerState { get; set; } = "";
    public string BowlerZip { get; set; } = "";
    public string BowlerPhoneNumber { get; set; } = "";

    public int TeamId { get; set; }

    public Team? Team { get; set; }
}