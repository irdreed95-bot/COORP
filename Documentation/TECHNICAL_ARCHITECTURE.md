# Technical Architecture

## Unity client
The Unity client owns rendering, local input, animation presentation, UI, and prediction. It must not be trusted as the source of truth for money, inventory grants, faction permissions, moderation, or player identity.

## Current prototype modules
- Player: third-person movement, needs, identity/profile.
- Save: local JSON save for offline prototype testing only.
- Inventory: item definitions and stack handling.
- Economy: wallet and bank-account transaction primitives.
- Jobs: ScriptableObject job definitions and shift payout.
- Factions: ScriptableObject faction/rank definitions and membership state.
- Onboarding: configurable step definitions with license/certificate gates.
- Phone: basic app navigation state.
- Properties: ownership and rental state.
- Vehicles: vehicle data and early arcade controller.
- Interaction: camera raycast scanner and extensible interactable base.
- UI: temporary mobile HUD for movement, status, interaction, jump, sprint, and save.
- Phone: basic app navigation state.
- Vehicles: vehicle definitions and an early arcade driving controller.
- Properties: purchase/rental ownership state with wallet payment checks.

## Production backend boundary
Before public multiplayer:
1. Add authenticated account and character APIs.
2. Move authoritative cash, inventory, property, faction, XP, and job rewards to the server.
3. Validate every client request server-side and enforce rate limits.
4. Persist state in a transactional database with backups.
5. Add audit trails for staff actions and economy changes.
6. Never ship OpenAI keys, database credentials, or admin secrets in the Unity client.

## Networking decision
The networking package and topology are intentionally not locked yet. Choose them after defining expected concurrent players, regions, authoritative simulation requirements, server budget, and hosting operations. A local save file is not multiplayer persistence.

## Prototype limitations
Primitive geometry and immediate-mode HUD are temporary scaffolding. Production work still needs authored 3D assets, animation controllers, navigation, UI prefabs, sound, content pipelines, networking, backend services, automated tests, and Android device profiling.
