# 🐰 Cybunny.MQ

A small, self-contained **RabbitMQ showcase project** set in the world of Neopia. Cybunny.MQ simulates the Neopian Pound — an adoption center where pets ("critters") are dropped off at the gate and picked up by caretakers who welcomes them into care.

It's built as a learning/demo project for producer–consumer messaging patterns with [RabbitMQ.Client](https://www.nuget.org/packages/RabbitMQ.Client) and .NET, wrapped in a bit of cozy, narrative flavor text.

> **Disclaimer:** This is an unofficial, non-commercial fan project created for educational purposes. It is not affiliated with or endorsed by Neopets, Inc. See [LICENSE](LICENSE) for details.

## How it works

The app runs as one of two roles, selected via a command-line argument:

| Role | Behaves as | What it does |
|---|---|---|
| `gate` | **Producer** | Periodically "generates" a new pet (random species, name, and wellbeing score) and publishes it to a durable RabbitMQ queue. |
| `caretaker` (default) | **Consumer** | Listens on the queue, "welcomes" each pet one at a time (simulated with a delay), then records it into a persisted world state file. |

```mermaid
flowchart LR
    subgraph Gate Process
        G[Gate] -- generates pet --> Q[("pound.arrivals\nqueue")]
    end
    subgraph Caretaker Process
        Q -- delivers one at a time --> C[Caretaker]
        C -- writes --> S[(world-state.json)]
    end
```

The caretaker uses RabbitMQ QoS (`prefetchCount: 1`) so that messages are handed out one at a time — simulating a world where multiple caretakers could be running concurrently without anyone getting overwhelmed by a flood of arrivals.

Both roles print their story beats to the console with a small typewriter effect for a bit of atmosphere.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (for RabbitMQ, and optionally for running the app itself)

## Getting Started

There are two ways to run Cybunny.MQ: fully containerized (Docker builds and runs everything, including gate and caretaker instances), or locally with `dotnet run` against a dockerized RabbitMQ.

### Option A — Run everything with Docker Compose

```bash
git clone https://github.com/iamrenan/cybunnymq.git
cd cybunnymq
docker compose up --build
```

This builds the app image from the [Dockerfile](Dockerfile) and starts three services:
- `rabbitmq` — the broker (management UI at [http://localhost:15672](http://localhost:15672), `guest` / `guest`)
- `gate` — one producer instance
- `carekeeper` — three consumer instances (`deploy.replicas: 3` in [docker-compose.yml](docker-compose.yml))

To get a *random* number of carekeeper instances instead of the fixed default of 3, use [up.ps1](up.ps1) instead:

```powershell
.\up.ps1
```

This picks a random replica count (2-5) and runs `docker compose up --build --scale carekeeper=<n>`.

All containers share a `world-state` volume so `data/world-state.json` persists across restarts.

### Option B — Run locally with `dotnet run`

#### 1. Clone the repository

```bash
git clone https://github.com/iamrenan/cybunnymq.git
cd cybunnymq
```

#### 2. Start RabbitMQ only

```bash
docker compose up rabbitmq -d
```

This starts RabbitMQ with the management plugin enabled:
- AMQP: `localhost:5672`
- Management UI: [http://localhost:15672](http://localhost:15672) (default credentials `guest` / `guest`)

#### 3. Restore and build

```bash
dotnet restore
dotnet build
```

#### 4. Run it

Cybunny.MQ needs at least one **gate** and one **caretaker** running to see pets flow through the system. Open two terminals:

```bash
# Terminal 1 — the producer, dropping off new pets
dotnet run gate

# Terminal 2 — the consumer, welcoming pets into care
dotnet run caretaker
```

Watch new critters arrive at the gate and get settled in by the caretaker in real time.

## Project structure

```
Core/
├── Generation/     # Random pet generation
├── Messaging/      # RabbitMQ connection/channel setup
├── Models/         # Pet and world state data models
├── Persistence/    # Load/save of world state to disk
└── Presentation/   # Flavor text banks and the typewriter console effect
data/
├── messages.json      # Narrative flavor text used by the caretaker persona
├── pet-names.json      # Pool of names used for generated pets
└── world-state.json    # Persisted roster of pets currently in care
Dockerfile             # Builds/runs the app image (gate or caretaker role)
docker-compose.yml     # rabbitmq + gate + carekeeper services
up.ps1                 # Starts the compose stack with a random carekeeper count
```

## Configuration

- **Pet names** and **flavor text** are data-driven from [data/pet-names.json](data/pet-names.json) and [data/messages.json](data/messages.json) — feel free to edit these to add your own names or messages.
- **World state** ([data/world-state.json](data/world-state.json)) persists the roster of pets and a running total of pets welcomed, so progress isn't lost between runs.
- RabbitMQ connection settings (credentials, queue name) are defined in [Core/Messaging/RabbitMQConnection.cs](Core/Messaging/RabbitMQConnection.cs). The host is read from the `RABBITMQ_HOST` environment variable, defaulting to `localhost` — docker-compose sets this to `rabbitmq` automatically for the `gate` and `carekeeper` services.

## License

Source code is licensed under the [MIT License](LICENSE). Neopets-related names and concepts are trademarks of their respective owners and are used here for non-commercial, educational purposes only — see the [LICENSE](LICENSE) file for the full disclaimer.
