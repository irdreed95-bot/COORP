# Game Design Implementation Map

This document translates the supplied 34-page CORRUPT STATE RP design into implementation domains. It is a working engineering map, not a claim that every feature is implemented.

## Player onboarding
- Citizen identity and registration
- Driving school and license progression
- RP academy completion and eligibility flags
- Phone number and basic phone shell
- New citizen reward package (subject to economy balancing)

## City and districts
- Downtown / state district
- Coastal district and harbor
- Rural forest and river district
- Mountain district
- Desert district and prison complex
- Arabic street naming system

## Civilian life
- Hunger and thirst
- Inventory and item definitions
- Housing and rental records
- Vehicle ownership and driving licenses
- Civilian jobs: mechanic, truck driver, fisher, farmer, miner, food vendor, cleaner, taxi, bus, app transport, media

## Public services and factions
- Government and ministries
- Police and traffic services
- Medical and ambulance services
- Civil defense
- Judiciary and court workflow
- Prison administration
- Bank services

## Vehicles and properties
- Vehicle definitions, early arcade driving controller, and future ownership/garage integration.
- Property definitions, purchase/rental state, and rent-expiry tracking.

## Economy
- Wallet and bank accounts
- ATM transactions
- Salary and job rewards
- Loans, collateral, repayment, auctions
- Business and property ownership

## Multiplayer and live operations
- Server-authoritative player state
- Authentication and character persistence
- RPC/event validation and anti-cheat boundaries
- Moderation actions and audit log
- Metrics, crash reporting, backup and restore

## Open decisions
- Final supported platforms beyond Android
- Exact world shard / region topology
- Final faction list, rank counts, and conflicting rank descriptions
- Vehicle catalog, economy prices, salaries, progression tuning
- Multiplayer networking stack and backend hosting budget
- Exact map scale and target device performance tier

## Implementation rule
Do not treat a feature as complete until it has code, scene/prefab integration, persistence where needed, tests, and a device build verification.
