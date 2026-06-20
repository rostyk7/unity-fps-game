# Unity 6 Demo 🎮⚙️

A clean demonstration of automated, headless multi-platform build pipelines for a Unity 6 FPS game.

## 🚀 Features

- **Headless CLI Builds:** Fully configured for command-line compilation, shifting build control from manual GUI clicks to rapid terminal execution.
- **Multi-Platform Targets:**
  - **WebGL:** Configured with disabled compression for immediate local server deployment without header hassle.
  - **Android:** Compiles directly into a ready-to-install standalone `.apk` package.
  - **iOS:** Exports an optimized Xcode project directory (`IL2CPP`) ready for native macOS compilation.
- **Fail-Safe Scripting:** Embedded `BuildScript.cs` automates platform switches and handles explicit exit codes to prevent silent compilation failures.

## 📂 Project Structure

```text
├── Assets/FPS/Editor/
│   └── BuildScript.cs      # Core headless CLI automation controller
├── ProjectSettings/        # Unified Unity engine project configurations
```
