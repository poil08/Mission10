using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10.Models;

// API controller responsible for retrieving bowler data from the database.
// This controller returns bowlers who belong to the Marlins or Sharks teams,
// which are then consumed by the React frontend application.
namespace Mission10.Controllers;

[ApiController]
[Route("[controller]")]
public class BowlingController : ControllerBase
{
    private readonly BowlingLeagueContext _context;

    public BowlingController(BowlingLeagueContext context)
    {
        _context = context;
    }

    [HttpGet("Bowlers")]
    public IActionResult GetBowlers()
    {
        var bowlers = _context.Bowlers
            .Include(b => b.Team)
            .Where(b => b.Team != null &&
                        (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
            .Select(b => new
            {
                b.BowlerFirstName,
                b.BowlerMiddleInit,
                b.BowlerLastName,
                TeamName = b.Team!.TeamName,
                b.BowlerAddress,
                b.BowlerCity,
                b.BowlerState,
                b.BowlerZip,
                b.BowlerPhoneNumber
            })
            .ToList();

        return Ok(bowlers);
    }
}