Age Signals Unity Package
===

## Description
Asks Google Play's Age Signals API (`com.google.android.play:age-signals` 0.0.3) for the player's age signal on Android and acts on every status: Minor-safe mode, conservative mode, safe defaults with retries. The package decides; the game connects the two results to its consent layer and its own popup.

## Dependencies
None. The Android library brings `com.google.android.play:age-signals` 0.0.3 through Gradle. No Manifest permission is added. R8 keeps the bridge class through the library's consumer rules.

## How to use
1. Add this package. It creates `AgeSignalsConfigs` in `Assets/Settings/AgeSignals/Resources` (or run `OneUp/AgeSignals/Create Missing Config`). `recheckAfterPauseSeconds` (default 3600) is how long the app must be in the background before it asks again. Without the asset the package uses the default.
2. Connect the results before starting:
```csharp
AgeCompliancePolicy.PersonalizedAdsAllowedChanged += GoogleConsentManager.SetPersonalizedAdsAllowed;
AgeSignalsService.Create();
```
3. Show your own age check popup when `AgeCompliancePolicy.Instance.TakeAgeCheckRequest()` returns true (once per session, for the UNKNOWN status), or listen to `AgeCompliancePolicy.AgeCheckRequested`.
4. Call `AgeSignalsService.Create()` only on builds published on Google Play. In the Editor and on other platforms the check fails, so the policy uses the safe defaults.

## Behaviour
| Status | Result |
|---|---|
| VERIFIED / DECLARED | upper age under 18: personalized ads off; otherwise allowed (consent decides) |
| SUPERVISED | personalized ads off |
| PENDING / DENIED | personalized ads off, significant-change feature off |
| UNKNOWN | personalized ads off, age check requested once |
| no status | allowed (consent decides) |
| failure | personalized ads off, retries after 5, 30, 120, 600 s, then none until the next start or long return |

The check runs at start and when the app returns after `recheckAfterPauseSeconds`. The answer is kept in memory only. Nothing logs or sends the age range, install ID, status or error message.

## Changelog
- 1.0.0: first version.
