using Microsoft.EntityFrameworkCore;

// Entity Framework database context used to interact with the
// Bowling League SQLite database. This class provides access to
// the Bowlers and Teams tables so the API can query and return data.
namespace Mission10.Models;

public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options)
    {
    }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }
}