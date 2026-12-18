<div align="center">

# 🧰 Unity Mobile Toolkit

**Ready-made, tested systems for Unity mobile games.**
Object pooling · Save system · AdMob with smart ad pacing · Unity IAP · Level progress · Audio · Events

![Unity](https://img.shields.io/badge/Unity-2021.3%2B-000000?style=flat-square&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)
![Platforms](https://img.shields.io/badge/Platforms-Android%20%C2%B7%20iOS-3DDC84?style=flat-square)
![Tests](https://img.shields.io/badge/Unit%20tests-28%20passing-2EA043?style=flat-square)
![UPM](https://img.shields.io/badge/Install-Unity%20Package%20Manager-6E5AEB?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

</div>

---

Every mobile game needs the same base systems: pooling so the game doesn't stutter, a save system that never loses progress, ads that don't annoy players, a shop, level stars and sound. This package gives you all of them in one clean, tested toolkit, so you can start on the gameplay on day one.

## Features

| System | What it does |
|---|---|
| **Object Pool** | Generic `ObjectPool<T>` plus `PrefabPool` for GameObjects. Prewarming, max size, `IPoolable` callbacks, no garbage per spawn. |
| **Save System** | Typed `Save` / `Load` with JSON. Safe writes (temp file, then swap), corrupt-file fallback, swappable storage for tests or cloud saves. |
| **Ads (AdMob)** | `AdsManager` with banner, interstitial and rewarded ads. Auto-reload, retry with back-off, fake editor ads for testing. |
| **Smart ad pacing** | `InterstitialPacer`: no ads in the first levels, at most one ad every N levels, and a cooldown between ads. Fully unit tested. |
| **In-app purchases** | `IAPManager` on top of Unity IAP: consumables, non-consumables, localized prices, restore purchases, and "Remove Ads" wired to the ad system. |
| **Level progress** | Stars per level, unlocks, totals and a "new best" event. Serializable, so it saves with one line. |
| **Audio** | Music cross-fade, pooled sound-effect voices, pitch variation, saved volume and haptics settings. |
| **Events** | ScriptableObject `GameEvent` channels to decouple gameplay, UI, audio and analytics. |

## Architecture

```mermaid
flowchart LR
    Game[Your gameplay code] --> AdsManager
    Game --> IAPManager
    Game --> SaveSystem
    Game --> PrefabPool
    Game --> AudioManager
    AdsManager --> Pacer[InterstitialPacer]
    AdsManager --> IAds{{IAdsService}}
    IAds --> AdMob[AdMobAdsService]
    IAds --> EditorAds[EditorAdsService]
    IAPManager --> IIAP{{IIAPService}}
    IIAP --> UnityIAP[UnityIAPService]
    IIAP --> EditorIAP[EditorIAPService]
    IAPManager -- Remove Ads --> AdsManager
    SaveSystem --> IStorage{{ISaveStorage}}
    IStorage --> File[FileSaveStorage]
    IStorage --> Memory[MemorySaveStorage]
```

Gameplay code only talks to managers and interfaces. Ad networks, stores and storage can be swapped (or mocked in tests) without touching the game.

## Installation

In Unity, open **Window › Package Manager › + › Add package from git URL** and paste:

```
https://github.com/iamakbarJahangir/Unity-Mobile-Toolkit.git
```

**Optional SDKs** (the toolkit detects them automatically):

| SDK | How it is detected | Without it |
|---|---|---|
| Google Mobile Ads (AdMob) v8+ via UPM `com.google.ads.mobile` | `UMT_ADMOB` define is added for you | Fake editor ads are used |
| Unity In-App Purchasing 4.x `com.unity.purchasing` | `UMT_IAP` define is added for you | Fake editor store is used |

If you imported AdMob as a `.unitypackage`, add `UMT_ADMOB` under **Player Settings › Scripting Define Symbols**.

## Quick start

**1. Object pooling**

```csharp
// Spawn instead of Instantiate, despawn instead of Destroy
GameObject bullet = PrefabPool.Instance.Spawn(bulletPrefab, muzzle.position, muzzle.rotation);
PrefabPool.Instance.Despawn(bullet);
```

**2. Saving progress**

```csharp
var save = new SaveSystem();
LevelProgress progress = save.Load("progress", new LevelProgress());

progress.CompleteLevel(levelIndex: 4, earnedStars: 3);
save.Save("progress", progress);
```

**3. Ads that respect the player**

```csharp
// Shows an interstitial only if the pacing rules allow it, then continues
AdsManager.Instance.OnLevelCompleted(() => LoadNextLevel());

// Rewarded ad
AdsManager.Instance.ShowRewarded(earned => { if (earned) AddCoins(50); });
```

**4. Shop**

```csharp
priceLabel.text = IAPManager.Instance.GetPrice("remove_ads");
IAPManager.Instance.Purchase("remove_ads", result => Debug.Log(result));
IAPManager.Instance.ProductGranted += id => { if (id == "coins_100") AddCoins(100); };
```

**5. Audio and haptics**

```csharp
AudioManager.Instance.PlayMusic(menuMusic);            // cross-fades
AudioManager.Instance.PlaySfx(tapClip, pitchVariation: 0.05f);
AudioManager.Instance.Haptic();
```

A full example is included as a sample: **Package Manager › Unity Mobile Toolkit › Samples › Demo**.

## Tests

Core logic is pure C# and covered by **28 NUnit tests** (Edit Mode):

- `ObjectPoolTests`: reuse, prewarm, callbacks, max size, double-release protection
- `SaveSystemTests`: round trip, missing keys, corrupt files, invalid keys
- `InterstitialPacerTests`: free levels, every-N-levels, cooldown, rewarded reset
- `LevelProgressTests`: unlocks, best stars, totals, locked levels, events

Run them in **Window › General › Test Runner › EditMode**. To run the package tests in your project, add this to `Packages/manifest.json`:

```json
"testables": ["com.akbarjahangir.mobiletoolkit"]
```

## Folder structure

```
Runtime/
  Core/       MonoSingleton base class
  Pooling/    ObjectPool<T>, PrefabPool, IPoolable
  Save/       SaveSystem, file and memory storage, serializers
  Ads/        AdsManager, InterstitialPacer, AdMob and editor services
  IAP/        IAPManager, Unity IAP and editor services
  Levels/     LevelProgress
  Audio/      AudioManager
  Events/     GameEvent, GameEventListener
Tests/Editor/ NUnit tests
Samples~/     Demo game controller
```

## Roadmap

- [ ] Firebase Analytics adapter for `GameEvent`
- [ ] Daily reward and streak system
- [ ] Localization helper
- [ ] Remote Config for ad pacing values

## License

MIT. Use it in personal and commercial games.

---

<div align="center">

Made by **Akbar Jahangir** · Unity Mobile Game Developer

[GitHub](https://github.com/iamakbarJahangir) · [LinkedIn](https://www.linkedin.com/in/akbarjahangir) · [YouTube](https://www.youtube.com/@akbarjahangirdev) · [Email](mailto:jahangirakbar015@gmail.com)

</div>
