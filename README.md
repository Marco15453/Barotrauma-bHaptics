# Barotrauma bHaptics Integration

![Status](https://img.shields.io/badge/Status-Early%20Development-orange)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![Language](https://img.shields.io/badge/Language-C%23-512BD4)
![Version](https://img.shields.io/badge/Version-0.0.0.1-lightgrey)

## About

Barotrauma bHaptics Integration is a client-side modification for Barotrauma that aims to bring immersive haptic feedback to the game through bHaptics devices.

The goal of this project is to enhance the atmosphere and immersion of Barotrauma by translating in-game events into physical haptic feedback.

Feel the dangers of Europa rather than just seeing and hearing them.

## Development Status

**This project is currently in early development.**

The initial integration with the bHaptics SDK has been successfully established. Gameplay-related haptic effects are currently planned and will be implemented progressively.

Features may be incomplete, experimental, or subject to change.

## Features & Roadmap

- [x] Initial bHaptics SDK integration
- [x] Client-side plugin implementation
- [x] Windows client support
- [ ] Damage feedback
- [ ] Directional damage feedback
- [ ] Weapon recoil feedback
- [ ] Explosion feedback
- [ ] Heartbeat feedback
- [ ] Oxygen deprivation feedback
- [ ] Water pressure feedback
- [ ] Electrical shock feedback
- [ ] Creature attack feedback
- [ ] Configurable haptic intensity
- [ ] Individual effect configuration
- [ ] Automatic device detection
- [ ] Steam Workshop release

## Supported Devices

The following devices are currently targeted for development and testing:

| Device | Status |
| --- | --- |
| bHaptics TactSuit | Planned |
| bHaptics TactSleeves | Planned |
| Other bHaptics devices | Untested |

Additional devices may be supported in the future.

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

Installation instructions will be provided once the first playable version is available.

## Building from Source

1. Clone this repository.
2. Open `bHapticsIntegration.sln` in Visual Studio.
3. Restore the required NuGet packages.
4. Configure `ModDeployDir` in `Build.props` to point to your Barotrauma `LocalMods` directory.
5. Build the solution.
6. Launch Barotrauma with LuaCsForBarotrauma and C# support enabled.
7. Enable the modification.

## Contributing

Contributions, suggestions, bug reports and feedback are welcome.

Please use the GitHub Issues section to report problems or suggest new haptic effects.

## Credits

- FakeFish and Undertow Games — Barotrauma
- Luatrauma — LuaCsForBarotrauma and LuaCsModTemplate
- bHaptics — Haptic hardware and SDK

## Disclaimer

This is an unofficial, community-developed modification.

This project is not affiliated with, endorsed by, or sponsored by FakeFish, Undertow Games or bHaptics.