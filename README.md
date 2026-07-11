![caption](images/kailiusDemo.gif)

# Kailius

In Kailius, players embark on an exhilarating adventure through a captivating 2D platforming world. Developed using Unity, this engrossing game is available for Android, Windows, and Linux platforms, allowing gamers to immerse themselves in its enchanting universe on their preferred devices.

Set in a realm brimming with excitement and challenges, Kailius offers a test of skill for players of all levels. With its diverse range of levels, the game keeps you engaged as the difficulty steadily increases, ensuring a thrilling experience from start to finish. Each level presents unique obstacles and puzzles that demand precise timing, nimble movements, and quick thinking to overcome.

Drawing inspiration from the pixelated aesthetics of classic 8-bit RPGs, Kailius presents a nostalgic visual style that resonates with fans of retro gaming. The carefully crafted PixelArt graphics breathe life into the game's characters, environments, and enemies, transporting players back to the golden era of gaming while still offering a fresh and modern experience.

![setup-screenshot](images/1.jpg)
![setup-screenshot](images/2.jpg)

## Requirements

| | |
|---|---|
| Engine | Unity **6000.3.19f1** (LTS) with Android Build Support |
| Android | 7.1+ (API 25), ARMv7 + ARM64 |
| Desktop | Windows, macOS, Linux standalone builds supported |

The original Play Store release targeted Android 5.0+; the Unity 6 engine raises the floor to Android 7.1.

## Getting started (first time with Unity)

### Editor setup (GUI)

1. Install [Unity Hub](https://unity.com/download).
2. In the Hub: **Installs → Install Editor → Archive**, pick **6000.3.19f1**, and tick **Android Build Support** (including OpenJDK and Android SDK & NDK Tools).
3. **Projects → Add** → select this repository folder.
4. Open the project (first import takes a few minutes), open `Assets/Scenes/Menu.unity`, and press **Play**.

Editor install from the terminal instead:

```bash
"/Applications/Unity Hub.app/Contents/MacOS/Unity Hub" -- --headless install \
  --version 6000.3.19f1 --changeset 7689f4515d75 \
  --module android --childModules --architecture arm64   # use x86_64 on Intel Macs
```

### Controls

- **Desktop**: `A`/`D` move, `Space` jump, `Escape` pause. Attack/bow via the on-screen buttons.
- **Mobile**: virtual joystick + on-screen attack, bow, and jump buttons.

## Running the tests

**GUI**: `Window → General → Test Runner → EditMode → Run All`.

**Headless** (the XML report is the source of truth — an empty run also exits 0):

```bash
UNITY=/Applications/Unity/Hub/Editor/6000.3.19f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -projectPath . -runTests -testPlatform EditMode \
  -testResults "$PWD/test-results.xml"
grep -o 'result="[^"]*"' test-results.xml | head -1
```

## Building

All build entry points live in [BuildTools.cs](Assets/Editor/BuildTools.cs) and throw on failure, so batchmode exit codes are trustworthy.

### Android App Bundle

```bash
UNITY=/Applications/Unity/Hub/Editor/6000.3.19f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -nographics -quit -projectPath . -buildTarget Android \
  -executeMethod BuildTools.BuildAab -logFile build.log
```

The AAB lands in `Builds/Kailius.aab` (override with `BUILD_OUTPUT_DIR`). Player settings applied on every build: target SDK 36, min SDK 25, IL2CPP, ARMv7+ARM64, predictive back, `appCategory="game"`.

**Signing**: without configuration the bundle is debug-signed (installable for testing, not uploadable). For a release build, export your upload keystore before building:

```bash
export UNITY_KEYSTORE_PATH=/absolute/path/to/upload.keystore
export UNITY_KEYSTORE_PASS=...
export UNITY_KEYALIAS_NAME=...
export UNITY_KEYALIAS_PASS=...
```

Credentials never enter the repository.

### Verifying the bundle

```bash
scripts/verify-aab.sh Builds/Kailius.aab /Applications/Unity/Hub/Editor/6000.3.19f1
```

Asserts target/min SDK, versionCode, package id, landscape + game category, predictive back, zero permissions, no ad identifiers, both ABIs, 16 KB page alignment, and no stray SDK classes in the dex.

### Desktop sanity build

```bash
"$UNITY" -batchmode -nographics -quit -projectPath . -buildTarget OSXUniversal \
  -executeMethod BuildTools.BuildMacSanity -logFile build-mac.log
```

## Release checklist (Play Console)

- The historical listing `com.waniapps.Kailius.game.android` belongs to the original author's signing key. Publishing under your own account requires your own application id (`ProjectSettings → Player → Package Name`) and upload keystore.
- Play requires a **privacy policy URL** and a completed **Data safety** form even for this zero-collection build (declare "no data collected/shared", Advertising ID = No).
- Target API 35 is mandatory now; this project already targets **36** (expected requirement from Aug 2026).
- Bump `AndroidBundleVersionCode` (in `BuildTools.ConfigureAndroid`) for every upload.

## Continuous integration

`.github/workflows/ci.yml` runs manifest validation and an editor-reference guard with no secrets. The Unity test and Android build jobs activate once these repository secrets exist (see [game-ci activation docs](https://game.ci/docs/github/activation)):

| Secret | Content |
|---|---|
| `UNITY_LICENSE` | Contents of your `Unity_lic.ulf` personal license file |
| `UNITY_EMAIL` / `UNITY_PASSWORD` | Unity account credentials |

Without them the Unity jobs self-skip and the pipeline stays green.

## Project structure

| Path | Purpose |
|---|---|
| `Assets/Scenes/` | `Menu` + 4 gameplay scenes; build order is load-bearing (levels advance by `buildIndex + 1`) |
| `Assets/Scripts/` | Game code: `Player/`, `Enemies/`, `Scores/`, `Camera/`, `Dialogues/`, `Menu/`, `Portal/`, `Otros/` |
| `Assets/Editor/` | `BuildTools` (headless builds) and the EditMode test suite |
| `Assets/Joystick Pack/` | Fenerax Studios virtual joystick (v2.1, vendored) |
| `Assets/TextMesh Pro/` | TMP Essential Resources (ugui 2.x line) |
| `Assets/Plugins/Android/` | Launcher manifest override (strips the engine-injected INTERNET permission) |
| `scripts/` | `verify-aab.sh` (bundle compliance checks), `check-editor-refs.sh` (CI guard) |

## Packages

| Package | Version | Role |
|---|---|---|
| `com.unity.render-pipelines.universal` | 17.3 | URP with the 2D Renderer |
| `com.unity.ugui` | 2.0 | UI + TextMesh Pro |
| `com.unity.2d.sprite` / `com.unity.2d.tilemap` | 1.0 | 2D tooling |
| `com.unity.test-framework` | 1.6 | EditMode tests |
| `com.unity.timeline` | 1.8 | Bundled timeline support |

## Credits

Created by [Daniel Aguilar (Walkator)](https://github.com/Walkator). Ported to Unity 6 and production-hardened by the Agenta Labs fork. Licensed under [MIT](LICENSE).
