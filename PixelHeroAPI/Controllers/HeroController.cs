using Microsoft.AspNetCore.Mvc;
using PixelHeroAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class HeroController : ControllerBase
{
    private static readonly string[] Names = { "CyberKnight", "PixelMage", "BitRogue", "VoxelPaladin" };
    private static readonly string[] Powers = { "8-bit Slash", "Low-Res Shield", "Sprite Duplicate", "Retro Heal" };

    [HttpGet("random")]
    public ActionResult<Hero> GetRandomHero()
    {
        var rng = new Random();
        var hero = new Hero(Names[rng.Next(Names.Length)], Powers[rng.Next(Powers.Length)], rng.Next(1, 10));
        return Ok(hero);
    }

    [HttpPost("buff")]
    public IActionResult BuffHero([FromBody] BuffRequest request)
    {
        var newLevel = request.CurrentLevel + 5;
        return Ok(new { 
            Message = $"O herói {request.Name} subiu de nível!", 
            NewLevel = newLevel,
            Status = "Pronto para o Boss Final"
        });
    }
}