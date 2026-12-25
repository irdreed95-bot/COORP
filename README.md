# CORRUPT STATE RP

A mobile-first open-world roleplay project built with Unity 6.3 LTS.

## Current repository state

The repository started empty and now contains a Unity project foundation and an editor-generated playable prototype scaffold. This is **not yet the complete roleplay game and no APK has been produced or verified**.

Implemented code foundations:
- Third-person character movement and camera follow.
- Android-oriented touch movement HUD with interact and save controls.
- Player identity/profile and local JSON persistence.
- Hunger and thirst needs.
- Wallet transactions and cash balance.
- Inventory item definitions and stack/capacity logic.
- Reusable job and faction/rank data definitions.
- Job assignment and shift payout, faction membership and rank progression.
- Citizen onboarding step framework, player XP progression, and phone navigation shell.
- Bank account, property ownership/rental, and early vehicle data/physics foundations.
- World interaction base class and raycast scanner.
- Editor scene generator and Android project settings bootstrap.
- Manual GitHub Actions Android APK workflow (release license intentionally deferred).

## Unity setup

1. Install Unity 6.3 LTS and Android Build Support (SDK, NDK, OpenJDK).
2. Open the repository root in Unity Hub.
3. In the Unity Editor, run **CORRUPT STATE > Generate Prototype Scene**.
4. Run **CORRUPT STATE > Apply Android Mobile Defaults**.
5. Open `Assets/Scenes/Prototype.unity` and press Play.

The prototype uses temporary primitive geometry. Production character models, city assets, animations, audio, and polished UI still need to be created and integrated.

## Android release build

The workflow is in `.github/workflows/android-apk.yml` and is manual-only. Unity licensing is deliberately not being configured during development. At the final release-build stage, configure the Unity license secret and required Android signing settings, run the workflow, then verify the APK on a real Android device.

## Design scope

See [the implementation map](Documentation/GAME_DESIGN_IMPLEMENTATION_MAP.md) and [technical architecture](Documentation/TECHNICAL_ARCHITECTURE.md). The feature scope is based on the supplied CORRUPT STATE RP design document. Unclear or conflicting specifications are tracked as open decisions.

## Roadmap

1. Project foundation and playable mobile prototype.
2. Character creation, citizen onboarding, phone, inventory and interaction.
3. City districts, roads, buildings and interiors.
4. Jobs, vehicles, housing, businesses and economy.
5. Government, factions, ranks, missions and public services.
6. Backend, accounts, server-authoritative persistence and multiplayer.
7. Performance, security, QA, device testing and APK release.
