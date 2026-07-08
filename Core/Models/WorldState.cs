namespace CybunnyMQ.Core.Models;


internal class WorldState
{
    public List<Pet> Roster { get; set; } = [];
    public int TotalPetsWelcomed { get; set; }
    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}