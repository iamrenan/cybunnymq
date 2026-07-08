using CybunnyMQ.Core.Generation;
using CybunnyMQ.Core.Messaging;
using CybunnyMQ.Core.Models;
using CybunnyMQ.Core.Persistence;
using CybunnyMQ.Core.Presentation;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var messages = new MessageBank("data/messages.json");
var store = new WorldStateStore("data/world-state.json");

var role = args.Length > 0 ? args[0].ToLowerInvariant() : "caretaker";

if (role == "gate")
{
    await RunGateAsync();
}
else
{
    var worldState = store.Load();

    if (worldState.TotalPetsWelcomed == 0)
    {
        TypeWriterEffect.Write(messages.Introduction);
    }
    await RunCaretakerAsync();
}

TypeWriterEffect.Write(messages.Introduction);

var state = store.Load();
if (state.TotalPetsWelcomed == 0)
{
    TypeWriterEffect.Write($"\n[Resuming — {state.TotalPetsWelcomed} critters welcomed so far, {state.Roster.Count} currently in the Corner.]\n");
}

/// Acts as producer, publishing messages to the RabbitMQ queue for the Carekeepers (Consumers).
async Task RunGateAsync()
{
    var (connection, channel) = await RabbitMQConnection.ConnectAsync();
    var names = new NameBank("data/pet-names.json");
    var generator = new PetGenerator(names);

    TypeWriterEffect.Write("[Gate] Critter Corner is now ready! New pets will arrive shortly. Press Ctrl+C to take a breath and come back later.");

    while (true)
    {
        await Task.Delay(Random.Shared.Next(2000, 30000));

        var pet = generator.Generate();
        var payload = JsonSerializer.Serialize(pet);
        var body = Encoding.UTF8.GetBytes(payload);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: RabbitMQConnection.ArrivalsQueue,
            mandatory: false,
            basicProperties: new BasicProperties { Persistent = true },
            body: body
            );

        Console.WriteLine($"[Gate] {messages.Random("new_pet", "arriving", pet.Species, pet.Name)}");
    }
}

/// Acts as the consumer. When new pets arrive, they should welcome them!
async Task RunCaretakerAsync()
{
    var (connection, channel) = await RabbitMQConnection.ConnectAsync();
    var store = new WorldStateStore("data/world-state.json");

    /// To simulate a world where we have more than one carekeeper, QoS is used. This ensures that each carekeeper only 
    /// receives one message at a time, and only when they have finished processing the previous one. This prevents 
    /// overwhelming a single carekeeper with too many arrivals at once.
    await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

    var caretaker = new AsyncEventingBasicConsumer(channel);

    caretaker.ReceivedAsync += async (_, eventArgs) =>
    {
        var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
        var pet = JsonSerializer.Deserialize<Pet>(json)!;

        TypeWriterEffect.Write($"[Caretaker] {messages.Random("cycy", "new_arrival", pet.Species, pet.Name)}");

        await Task.Delay(Random.Shared.Next(5000, 55000)); // Simulates the time taken to welcome the new pet.

        pet.Status = PetStatus.InCare;

        store.Mutate(state =>
        {
            state.Roster.Add(pet);
            state.TotalPetsWelcomed++;
        });

        TypeWriterEffect.Write($"[Caretaker] {messages.Random("cycy", "care_assigned", pet.Species, pet.Name)}");

        await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
    };

    await channel.BasicConsumeAsync(queue: RabbitMQConnection.ArrivalsQueue, autoAck: false, consumer: caretaker);

    TypeWriterEffect.Write("[Caretaker] Ready and waiting for new arrivals...\n");

    await Task.Delay(Timeout.Infinite);
}
