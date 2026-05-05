namespace PixelHeroAPI.Models;

    public record Hero(string Name, string Power, int Level);
    public record BuffRequest(string Name, int CurrentLevel);