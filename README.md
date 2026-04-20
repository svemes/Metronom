# Metronome App

An Android metronome app built with .NET MAUI Blazor Hybrid for Android 16 (Pixel 9a).

## Features

### Tempo Control
- **BPM range**: 40–180 BPM
- **Slider** for quick adjustment
- **Number input** for direct entry
- **Tap tempo** (average of intervals, 2s timeout)
- **±5 BPM buttons** for fine-tuning
- Tempo adjustable during playback

### Time Signatures
- 7 selectable time signatures: 2/4, 3/4, 4/4, 5/4, 6/8, 7/8, 12/8
- First beat highlighted with accent sound

### Sound Sets
- **Beeps**: 1200 Hz (accent) / 800 Hz (normal)
- **Drums**: Kick (sine sweep + transient) / Hi-hat (filtered noise)
- All sounds programmatically generated as WAV

### UI & Theming
- Minimal single-page UI without navigation
- **Portrait**: Vertical layout
- **Landscape**: Two-column layout
- **Dark/light mode** automatically follows system setting
- Settings (BPM, time signature, sound set) are persisted

## Tech Stack

- **.NET 10 MAUI Blazor Hybrid**
- **C#**
- **Android SoundPool** – Audio engine (low latency, preloaded sounds)
- **Android 16 (API 36)** – Target platform

## Architecture

### Services
- `IAudioService` – Interface for swappable audio implementations
- `SoundPoolAudioService` – Android SoundPool with preloaded WAV files
- `MetronomeService` – Timer logic, persistence, thread safety
- `AudioGenerator` – Programmatic WAV generation (beep, kick, hi-hat)

### Models
- `MetronomeSettings` – BPM, time signature, constraints
- `SoundSets` – Sound set types and definitions

### Components
- `Metronome.razor` – Main UI (single page)

## Build & Installation

### Prerequisites
- .NET 10 SDK
- Android SDK with API Level 36
- Visual Studio 2022+ (with MAUI workload) or CLI
- Android emulator or physical device (USB debugging enabled)

### Step by Step: From Project to APK

1. **Open project in Visual Studio**
   - Open `MetronomApp.csproj` or `MetronomApp.sln`
   - Visual Studio automatically recognizes the .NET MAUI project

2. **Restore NuGet packages**
   ```bash
   dotnet restore -f net10.0-android
   ```

3. **Build (Debug)**
   ```bash
   dotnet build -f net10.0-android
   ```

4. **Start emulator & deploy app**
   - In Visual Studio: Select emulator from dropdown → F5 (Debug) or Ctrl+F5 (without debug)
   - Or via CLI:
   ```bash
   dotnet build -t:Run -f net10.0-android
   ```
   > Emulator must be running first. Start via Android Device Manager in VS or:
   > ```bash
   > emulator -avd Pixel_9a
   > ```

5. **Create APK (Release)**
   ```bash
   dotnet publish -f net10.0-android -c Release
   ```
   The signed APK is located at:
   ```
   bin/Release/net10.0-android/publish/dev.sven.metronom-Signed.apk
   ```

6. **Install APK on device**
   ```bash
   adb install bin/Release/net10.0-android/publish/dev.sven.metronom-Signed.apk
   ```
   Or copy the APK to the device via USB/cloud and install manually (allow unknown sources).

> **Note:** The release APK is signed with a debug keystore. For the Play Store, a custom signing certificate must be configured.


## Known Limitations

- Volume controlled via hardware buttons (no in-app slider)
- Drum sounds are synthetically generated (no real samples)
- No subdivisions (8th, 16th notes)
- No preset storage for multiple tempos
