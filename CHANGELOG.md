# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [2.1.0] - 2026-07-12

### Changed
- Engine upgraded from Unity 2020.1.1f1 to Unity 6000.3.19f1 (LTS), including
  the LWRP-shim to URP 17.3 migration and TextMesh Pro resources refreshed from
  the merged `com.unity.ugui` 2.x package.
- Android target SDK raised 30 → 36, minimum SDK 21 → 25 (engine floor);
  version code 2 → 3.
- `Rigidbody2D.velocity` call sites migrated to `linearVelocity`.
- Scenes and render pipeline assets re-serialized in the Unity 6 format.
- All inspector-tunable fields converted from public to `[SerializeField] private`;
  cross-class access now flows through properties and the `Stats.Instance` /
  `ScoreManager.Instance` singletons.
- Save writes now flush to disk immediately, so progress survives the app being
  killed on mobile.

### Added
- Predictive back support and `appCategory="game"` (Android 15/16 compliance).
- Headless build entry points (`BuildTools.ConfigureAndroid`, `BuildTools.BuildAab`,
  `BuildTools.BuildMacSanity`) with keystore configuration from
  `UNITY_KEYSTORE_*` environment variables.
- Bundle verification script (`scripts/verify-aab.sh`): SDK levels, ABIs,
  16 KB page alignment, permission and ad-identifier absence checks.
- EditMode test suite covering the save system, build configuration, and
  project invariants.
- GitHub Actions pipeline: static checks always run; Unity test/build jobs
  self-skip until license secrets are configured.
- `.gitignore`; `Library/`, IDE artifacts, and build outputs are no longer
  tracked (repository history shrank by ~59,000 files).

### Removed
- Ads/analytics residue: legacy `unityanalytics` module, hardware statistics
  flag, unused `unitywebrequest`/`video` engine modules; the release bundle
  requests zero Android permissions.
- Deprecated packages (`collab-proxy`, `ide.vscode`, standalone `textmeshpro`,
  `render-pipelines.lightweight`) and orphaned render pipeline assets.
- Dead code: orphaned play-button script, unused fields/methods, per-frame
  destroy scheduling, leftover debug logging.

### Fixed
- Black screen in every gameplay scene: URP culls `Light2D` objects with the
  camera culling mask (LWRP did not), and the global lights sat on the
  `Default` layer that every gameplay camera excludes. The affected lights now
  live on the `Player` layer, and a new EditMode test fails if an active light
  in a build scene lands on a camera-culled layer again.

## [2] - 2020

- Original Google Play release by Daniel Aguilar (Walkator).
