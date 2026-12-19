# SnippetTool

A Snipping Tool–style screen capture app with history navigation.

- **New snip** (Ctrl+N): drag to select a region (Esc cancels). The snip is saved and copied to the clipboard.
- The app starts empty. **Back** (Left arrow) shows the most recent screenshot, and further Back presses step through earlier ones. **Forward** (Right arrow) steps through later ones.
- Screenshots are stored in `Pictures\Screenshots`, the same folder the Windows Snipping Tool uses, so existing screenshots appear in the history.

## Download

Download `SnippetTool-<version>-win-x64.exe` from the [Releases](../../releases) page and run it. No .NET installation is required.

Windows SmartScreen may show a warning the first time you run the app because the executable is not code-signed. Click **More info**, then **Run anyway**.

## Build from source

Requirements:

- Windows 10 or 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 or later (optional, for the IDE workflow)

Using the command line:

```
git clone https://github.com/ChrisAdamPerry/SnippetTool.git
cd SnippetTool
dotnet run --project SnippetTool.csproj
```

Or open `SnippetTool.slnx` in Visual Studio and press F5.

To create a single-file executable that doesn't need .NET installed:

```
dotnet publish SnippetTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

The executable is written to `publish\SnippetTool.exe`.

## Releasing

Push a version tag to build the executable and publish it as a GitHub release:

```
git tag v1.0.0
git push origin v1.0.0
```

The `Release` workflow (`.github/workflows/release.yml`) attaches `SnippetTool-v1.0.0-win-x64.exe` to the release with auto-generated notes. You can also run the workflow manually from the **Actions** tab. In that case it uploads the executable as a build artifact instead of creating a release.