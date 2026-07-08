namespace CybunnyMQ.Core.Models;

internal enum PetStatus
{
    Arrived, InCare, Waitlisted, Matched
}

internal enum PetSpecies
{
    Acara, Aisha, Blumaroo, Bori, Bruce, Buzz, Chia, Chomby, Cybunny, Draik,
    Elephante, Eyrie, Flotsam, Gelert, Gnorbu, Grarrl, Grundo, Hissi, Ixi,
    Jetsam, Jubjub, Kacheek, Kau, Kiko, Koi, Korbat, Kougra, Krawk, Kyrii,
    Lenny, Lupe, Lutari, Meerca, Moehog, Mynci, Nimmo, Ogrin, Peophin, Poogle,
    Pteri, Quiggle, Ruki, Scorchio, Shoyru, Skeith, Techo, Tonu, Tuskaninny,
    Uni, Usul, Vandagyre, Varwolf, Wocky, Xweetok, Yurble, Zafara
}


internal class Pet
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required PetSpecies Species { get; init; }
    /// <summary>
    /// In a scale from 1 to 10, defines the pet priority for care. 1 is the lowest priority, 10 is the highest.
    /// </summary>
    public int Wellbeing { get; init; }
    public DateTimeOffset ArrivedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public PetStatus Status { get; set; } = PetStatus.Arrived;
}