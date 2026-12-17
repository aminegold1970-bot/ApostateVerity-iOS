# Apostate Verity — iOS Port

A Unity port of the Windows demo **Apostate Verity 0.1.10** by KitDaGames, targeting iPhone and iPad with a complete touch-control layer while keeping the original keyboard, mouse, and gamepad bindings.

> **Status: code complete, first CI build pending.**
> The reconstructed Unity project, touch HUD, mobile settings, iOS build script, and GitHub Actions pipeline are in place. The IPA has not yet been produced or tested on a device; the first workflow run will validate compilation, code signing setup, and the final archive. Treat any artifact from an early run as a test build.

## Repository layout

```
UnityProject/                  Unity 2022.3.62f3 project
  Assets/                      Reconstructed game assets, scenes, scripts
    Editor/iOSBuild.cs         Batch-mode iOS build entry point
    Scripts/Mobile/            Runtime touch HUD and input bridge
  Packages/                    Built-in modules and embedded shader-only URP packages
  ProjectSettings/             Player and build settings
iOS/AppIcon.appiconset/        Opaque iOS app icon catalog (18 sizes)
.github/workflows/ios.yml      macOS Unity build + unsigned IPA pipeline
Reference/                     Local-only original Windows assemblies (git-ignored)
```

## Source

- Original build: `ApostateVerity_Demo_win_0.1.10`
- Unity version: `2022.3.62f3`
- Engine modules and managed plugins were reconstructed from the shipped Windows player; serialized script GUIDs are preserved.

## Mobile controls

On iOS the game creates a safe-area landscape HUD at runtime:

| Control | Action |
| --- | --- |
| Left thumb joystick | Movement (push to the edge to crouch) |
| `ATK` | Melee |
| `JUMP` | Jump |
| `DODGE` | Dodge |
| `USE` | Interact |
| `DEF` | Hold to defend |
| `HEAL` | Hold to heal |
| `MENU` | Pause / resume |
| `NEXT` | Advance dialogue, close item information |

The HUD hides itself during pause, dialogue, item information, prayer, events, and loading screens so the original UGUI menus stay directly touchable. World interaction prompts (Save, Pick up, Talk, Enter) are tappable directly and trigger the same Interact action as the `USE` button. Desktop keyboard, mouse, and gamepad paths are unchanged.

## Requirements

- Unity `2022.3.62f3` with iOS Build Support
- macOS with Xcode 15 or 16 for the final IPA (CI uses Xcode 16.4)
- An activated Unity license for batch-mode builds

## Building on GitHub Actions

The workflow runs on `macos-15` (arm64, Xcode 16.4) by default instead of `macos-latest` (macOS 26 / Xcode 26), installs Unity `2022.3.62f3` with the iOS module through Unity's official CLI, activates the license, builds the Xcode project, replaces the app icon catalog, archives unsigned, and packages a `.ipa`.

If the `macos-15` queue is long, dispatch the workflow with the `runner` input set to another label:

| `runner` | Image |
| --- | --- |
| `macos-15` (default) | macOS 15, arm64 (M1), Xcode 16.4 |
| `macos-15-intel` | macOS 15, Intel (4 CPU, 14 GB RAM) |
| `macos-26` | macOS 26, arm64 (M1), Xcode 26 |
| `macos-latest` | currently `macos-26` |

The Unity editor cache is keyed by runner architecture, so switching between arm64 and Intel labels re-downloads Unity once.

### Required secret

Personal (free) Unity licenses use account activation:

| Secret | Value |
| --- | --- |
| `UNITY_EMAIL` | Email used to sign in to Unity |
| `UNITY_PASSWORD` | Unity account password |

Add them under **Settings → Secrets and variables → Actions** in the repository.

Notes:

- The workflow calls `Unity.Licensing.Client --activate-all --include-personal`, the supported headless Personal activation path. Paid Plus/Pro seats are activated automatically when present.
- **Two-factor authentication blocks automated sign-in.** If the account uses 2FA, provide a `UNITY_LICENSE` secret containing a valid `.ulf` file instead. A Personal `.ulf` is machine-bound, so it may need to be regenerated for the runner; the account route is preferred.
- A paid license can alternatively supply `UNITY_SERIAL` alongside email/password.
- `UNITY_LICENSE` may also be supplied in addition to email/password as a fallback.

### Running the build

1. Open **Actions → iOS unsigned IPA → Run workflow**.
2. Optionally override `bundle_id`, `version`, `build_number`, or `runner`.
3. Wait for the macOS job (the first run installs Unity and imports the project; later runs use caches).
4. Download the **ApostateVerity-iOS-unsigned** artifact, which contains:
   - `ApostateVerity-unsigned.ipa`
   - `ApostateVerity-dSYMs.zip` (symbols for crash reports)

A push to `main` also triggers the workflow.

### Building locally

```bash
/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity \
  -batchmode -nographics -quit -accept-apiupdate -logFile - \
  -buildTarget iOS \
  -projectPath "$PWD/UnityProject" \
  -executeMethod iOSBuild.Build \
  -buildPath "$PWD/build/iOS" \
  -bundleId com.kitdagames.apostateverity \
  -bundleVersion 0.1.10 \
  -buildNumber 1 \
  -targetOs 15.0
```

Then archive the generated project:

```bash
xcodebuild -project build/iOS/Unity-iPhone.xcodeproj \
  -scheme Unity-iPhone -configuration Release -sdk iphoneos \
  -destination "generic/platform=iOS" -archivePath build/ApostateVerity.xcarchive \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO archive
```

The exported project is an Xcode project, not a signed IPA. Signing and installation are separate steps.

## Installing the unsigned IPA

The workflow produces an **unsigned** IPA. iOS will not install it directly; it must be re-signed with an Apple ID or developer certificate.

### Option A — Sideloadly (free Apple ID)

1. Install [Sideloadly](https://sideloadly.io/) on Windows or macOS.
2. Connect the iPhone/iPad and select the IPA.
3. Enter an Apple ID; Sideloadly signs the app with a free development certificate.
4. Install, then trust the developer under **Settings → General → VPN & Device Management**.
5. Free-account signatures expire after 7 days; re-sideload to renew.

### Option B — AltStore / SideStore

Use the same IPA with AltStore or SideStore for automatic 7-day refresh while the device can reach the AltServer instance.

### Option C — Paid Apple Developer account

Re-sign the IPA with a development or distribution certificate and a matching provisioning profile (for example with `codesign` + `embedded.mobileprovision`, or with Xcode after opening the exported project). A paid account allows ad-hoc distribution to registered devices and longer-lived signatures.

### Signing in CI

The current workflow intentionally archives with code signing disabled, so it needs no Apple certificate. To produce a signed IPA in CI, add these secrets and a signing/export step:

- `APPLE_CERTIFICATE_P12` (base64)
- `APPLE_CERTIFICATE_PASSWORD`
- `APPLE_PROVISIONING_PROFILE` (base64)
- `APPLE_TEAM_ID`

This is not configured yet. The unsigned artifact is the supported output.

## Configuration

| Setting | Default | Where |
| --- | --- | --- |
| Bundle identifier | `com.kitdagames.apostateverity` | workflow input `bundle_id`, `-bundleId`, or `IOS_BUNDLE_ID` |
| Marketing version | `0.1.10` | workflow input `version`, `-bundleVersion`, or `IOS_BUNDLE_VERSION` |
| Build number | `1` | workflow input `build_number`, `-buildNumber`, or `IOS_BUILD_NUMBER` |
| Minimum iOS | `15.0` | workflow env `IOS_TARGET_OS` or `-targetOs` |

The build script also enforces IL2CPP, ARM64, Release, low managed stripping, Metal, landscape orientation, hidden status bar, and full-screen iPad.

## Verification status

- All serialized script GUIDs resolve to scripts or plugin assemblies.
- All referenced shader GUIDs resolve; URP quality assets and shader includes are present.
- Mobile input and settings code has been reviewed against the scene/prefab serialization.
- The project has not been compiled in a Unity Editor on the authoring machine; compile and runtime verification happens in the macOS workflow.

## Legal

Game assets, code, and trademarks remain the property of KitDaGames and their respective owners. This repository is a technical preservation/porting effort; do not redistribute the original game assets without permission.
