# GameHelper2 PluginSmokeTest

A deliberately tiny diagnostic plugin for **MordWraith GameHelper v1.5.11**.

It does not read game memory, automate inputs, or draw an in-game overlay. Its purpose is to verify the plugin build/load pipeline before we start modifying real features.

## Build without installing development tools locally

1. Create a new **public or private GitHub repository**.
2. Upload the contents of this folder to its root (including the hidden `.github` folder).
3. Open the repository's **Actions** tab.
4. Select **Build GameHelper2 test plugin** and click **Run workflow**.
5. When the run finishes, open it and download the `PluginSmokeTest` artifact.

GitHub Actions performs the build on a Windows runner. You do not need Visual Studio or the .NET SDK on your PC.

## Install

1. Close GameHelper.
2. Back up your existing `Plugins` folder.
3. Create `Plugins/PluginSmokeTest/` in your GameHelper installation.
4. Put `PluginSmokeTest.dll` from the downloaded artifact in that folder.
5. Start GameHelper and enable **PluginSmokeTest** in the Plugins window.

Expected description: `Minimal plugin used to verify independent build, loading and reload.`

The plugin settings panel should display `PluginSmokeTest loaded successfully.`

## What this test proves

- The plugin can be compiled as a separate project against the v1.5.11 source.
- GameHelper discovers and instantiates the plugin DLL.
- Its enable/disable lifecycle callbacks run.

It does **not** by itself prove that hot reload works in the running application. We will test that separately after confirming the plugin loads.

## Important

This is a source/build scaffold, not a precompiled DLL. The GitHub Actions workflow creates the DLL and exposes it as a downloadable artifact.
