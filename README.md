# LabKit — The Essential Utility Library for SCP:SL LabAPI

[![NuGet](https://img.shields.io/badge/nuget-v1.0.0-blue.svg)](https://www.nuget.org/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

**[English](README.md)** | **[Türkçe](README-TR.md)** | **[Русский](README-RU.md)**

LabKit is a high-performance, modular C# utility framework specifically built for **SCP: Secret Laboratory LabAPI** plugin developers. It removes boilerplate code and provides clean, battle-tested abstractions for HUDs, combat mechanics, spatial audio, radio channels, zone triggers, room transformations, and visual particle systems.

---

## Key Modules (41 Modules — 57 Source Files)

| Module | Namespace | Purpose |
| :--- | :--- | :--- |
| **Visual Particles** | `LabKit.Visuals` | Toxic gas, EMP shockwaves, spark bursts, and player-attached particle emitters |
| **Zone Trigger & Manager** | `LabKit.Zones` | 3D Sphere & Box boundary triggers with entry/exit events |
| **Radio Frequency Engine** | `LabKit.Radio` | Channels (100.0-109.9), encryption keys, and distance-based static noise |
| **Ability & Cooldown Manager** | `LabKit.Abilities` | Cooldown timers, multi-charge systems, and key-binding triggers |
| **Room Decorator & Lighting** | `LabKit.World` | Emergency lighting, blackouts, and relative 3D prop/barrier placement |
| **Stacked HUD Feed** | `LabKit.UI` | Timed, multi-line proximity-filtered chat/killfeed overlay |
| **Status HUD Helper** | `LabKit.UI` | Dynamic colored TPS, custom health bars, and player status bars |
| **Text Sanitizer** | `LabKit.UI` | Rich Text exploit prevention, tag stripper, whitespace normalization |
| **Overlay Engine** | `LabKit.Display` | Priority-ordered, flicker-free element renderer with custom offsets & sizes |
| **CASSIE Builder & Queue** | `LabKit.Audio` | Non-overlapping priority CASSIE queue and NATO phonetic generator |
| **Spatial Audio & Zones** | `LabKit.SpatialAudio` | 3D positioned audio descriptors attached to players, dummies, or world |
| **Damage Pipeline** | `LabKit.Damage` | Chainable damage modifiers (armor, resistance, SCP vulnerability) |
| **Round Scenario Engine** | `LabKit.Scenario` | Timed round event scheduler with recurring interval triggers |
| **Dice Roller & Loot** | `LabKit.Loot` | Dice notation parser (e.g. `2d6+3`), weighted loot drop tables |
| **Player Tag Manager** | `LabKit.Tags` | Priority-ordered, timed, custom colored TMP name tags |
| **Round Stats Tracker** | `LabKit.RoundStats` | Per-round kill, damage, distance, and leaderboard tracking |
| **Spawn Wave Builder** | `LabKit.Spawning` | Weighted and guaranteed custom respawn wave allocator |
| **Atomic Storage** | `LabKit.Storage` | Crash-safe atomic JSON file reader/writer |
| **Safe Timers & Anti-Spam** | `LabKit.Timing` | Cancellable async safe timers and lock-free action throttlers |

---

## Installation via NuGet

```xml
<PackageReference Include="LabApi.LabKit" Version="1.0.0" />
```

Or place `LabKit.dll` directly into your server's `dependencies/` folder.

---

## Quick Start Examples

### Visual Particles & Gas Zones

```csharp
var toxicGas = ParticleDescriptor.CreateToxicGas("gas_hcr", roomCenter, radius: 8f, duration: 15f);
ParticleManager.Instance.Spawn(toxicGas);
```

### Proximity HUD Chat Feed

```csharp
StackedHudFeed.Instance.Push(
    senderId: player.UserId,
    senderName: player.Nickname,
    content: TextSanitizer.EscapeTags(messageText),
    category: "RADIO",
    colorHex: "#00FFCC",
    durationSeconds: 5f,
    worldPosition: player.Position);
```

### Radio Transmission with Distance Noise

```csharp
var tx = new RadioTransmission(sender.UserId, sender.Nickname, 104.5f, "Alpha-1 reporting in!", sender.Position);
string received = RadioManager.Instance.ProcessTransmissionForReceiver(tx, receiver.Position);
```

---

## License
MIT
