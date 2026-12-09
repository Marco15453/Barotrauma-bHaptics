# Barotrauma bHaptics Integration

![Status](https://img.shields.io/badge/Status-Early%20Development-orange)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![Language](https://img.shields.io/badge/Language-C%23-512BD4)
![Version](https://img.shields.io/badge/Version-0.0.0.2-lightgrey)

## About

Barotrauma bHaptics Integration is a client-side modification for Barotrauma that brings immersive haptic feedback to the game through bHaptics devices.

The goal of this project is to enhance the atmosphere and immersion of Barotrauma by translating in-game events into physical haptic feedback.

**Feel the dangers of Europa rather than just seeing and hearing them.**

## Development Status

**This project is currently in early development.**

The bHaptics SDK integration, startup confirmation and limb-specific damage feedback have been successfully implemented and tested.

Additional gameplay-related haptic effects will be implemented progressively.

Features may be incomplete, experimental, or subject to change.

## Features & Roadmap

### Core Integration

- [x] Initial bHaptics SDK integration
- [x] Client-side plugin implementation
- [x] Windows client support
- [x] Haptic startup confirmation
- [x] Harmony patch integration
- [ ] Automatic device detection
- [ ] Configurable haptic intensity
- [ ] Individual effect configuration

### Combat

- [x] Damage feedback
- [x] Limb-specific damage feedback
- [x] Dynamic damage intensity scaling
- [x] Directional torso damage feedback
- [ ] Weapon recoil feedback
- [ ] Melee attack feedback
- [ ] Explosion feedback
- [ ] Creature attack feedback
- [ ] Turret firing feedback

### Health

- [ ] Heartbeat feedback
- [ ] Oxygen deprivation feedback
- [ ] Electrical shock feedback
- [ ] CPR feedback
- [ ] Water pressure feedback

### Environment & Equipment

- [ ] Submarine collision feedback
- [ ] Welding tool feedback
- [ ] Plasma cutter feedback
- [ ] Diving scooter feedback

### Compatibility & Release

- [ ] Multiplayer compatibility testing
- [ ] Optional Neurotrauma compatibility
- [ ] Steam Workshop release
- [ ] bHaptics community integration submission

## Damage Feedback

Damage feedback is based on the affected body part and the amount of damage received by the locally controlled character.

Haptic intensity is dynamically scaled according to the severity of the damage, reaching the maximum configured pattern intensity at 50 damage points.

Directional torso feedback distinguishes between frontal and rear impacts.

### Supported Body Regions

| Body Region | TactSuit | TactSleeves |
| --- | --- | --- |
| Torso | Supported | — |
| Waist | Supported | — |
| Left Arm | Supported | Supported |
| Right Arm | Supported | Supported |
| Left Forearm | Supported | Supported |
| Right Forearm | Supported | Supported |
| Left Hand | — | Supported |
| Right Hand | — | Supported |

Unsupported body regions are intentionally excluded to avoid misleading haptic feedback.

## Supported Devices

The integration primarily focuses on devices suitable for desktop gameplay.

| Device | Status |
| --- | --- |
| bHaptics TactSuit Air | Supported and tested |
| bHaptics TactSuit Pro | Expected to work, untested |
| Other TactSuit models | Untested |
| bHaptics TactSleeves | Supported and tested |
| bHaptics TactGloves | Not currently planned |
| bHaptics Tactosy Feet | Not currently planned |
| bHaptics TactVisor | Not currently planned |

Additional devices may be supported in the future based on community feedback.

The goal is to provide meaningful and location-specific haptic feedback rather than triggering vibrations for every possible gameplay event.

## Requirements

- Barotrauma
- LuaCsForBarotrauma with C# support enabled
- bHaptics Player
- Compatible bHaptics hardware
- Windows

Linux and macOS are not currently supported by this project.

## Multiplayer

The modification is designed to operate entirely on the client side.

The goal is to provide haptic feedback without requiring additional server-side modifications or affecting other players.

Multiplayer compatibility has not yet been fully tested.

## Installation

Installation instructions will be provided once the first public version is available.

A Steam Workshop release is currently planned.

## Building from Source

1. Clone this repository.
2. Open `bHapticsIntegration.sln` in Visual Studio.
3. Restore the required NuGet packages.
4. Configure `ModDeployDir` in `Build.props` to point to your mod directory inside Barotrauma's `LocalMods` directory.
5. Build the solution.
6. Launch Barotrauma with LuaCsForBarotrauma and C# support enabled.
7. Enable the modification.
8. Ensure bHaptics Player is running and your haptic devices are connected.

## Contributing

Contributions, suggestions, bug reports and feedback are welcome.

Please use the GitHub Issues section to:

- Report bugs
- Suggest new haptic effects
- Report compatibility issues
- Provide feedback on existing haptic patterns

## Credits

- FakeFish and Undertow Games — Barotrauma
- Luatrauma — LuaCsForBarotrauma and LuaCsModTemplate
- bHaptics — Haptic hardware, SDK and Designer

## Disclaimer

This is an unofficial, community-developed modification.

This project is not affiliated with, endorsed by, or sponsored by FakeFish, Undertow Games or bHaptics.