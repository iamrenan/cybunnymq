
using CybunnyMQ.Core.Models;
using CybunnyMQ.Core.Presentation;

namespace CybunnyMQ.Core.Generation
{
    internal class PetGenerator(NameBank names)
    {
        public Pet Generate() => new()
        {
            Name = names.Random(),
            Species = (PetSpecies)new Random().Next(Enum.GetValues<PetSpecies>().Length),
            Wellbeing = new Random().Next(1, 11),
        };
    }
}
