# Changelog

## 2.0.0 - SPT 5.0

- Ported to SPT 5.0 (EFT 1.3.5, IL2CPP, BepInEx 6 / BepInXDX, .NET 10).
- Overlay updates and IMGUI drawing now run on an injected `MonoBehaviour`.
- Vanilla `WildSpawnType` now runs through 85. Black Division, Wedge and vsRF/RUAF ship in the client, so they get named rows instead of falling through as unknown custom roles.
- Custom factions from MoreBotsAPI are still resolved above the vanilla ceiling, now 85.
- Fika co-op counting still uses the shared player list when Fika is installed.
- Settings live in the Configuration Manager (F1 by default).
