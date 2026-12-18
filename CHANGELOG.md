# Changelog

All notable changes to this package are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and [Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-18

### Added
- `ObjectPool<T>` and `PrefabPool` with prewarming, max size and `IPoolable` callbacks.
- `SaveSystem` with safe file writes, corrupt-file fallback and swappable storage.
- `AdsManager` with AdMob banner, interstitial and rewarded ads, auto-reload and retry.
- `InterstitialPacer` for player-friendly ad frequency.
- `IAPManager` with Unity IAP, localized prices, restore purchases and Remove Ads.
- `LevelProgress` with stars, unlocks and events.
- `AudioManager` with music cross-fade, pooled SFX voices and haptics.
- `GameEvent` ScriptableObject event channels.
- 28 Edit Mode unit tests and a demo sample.
