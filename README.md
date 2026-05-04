# SD Image Renamer

A Windows desktop app for batch-renaming Stable Diffusion output images. It strips the existing numeric suffix, prepends a zero-padded counter and two random alphanumeric characters, and keeps the original suffix intact — giving each file a stable, sortable name while preserving its generation number.

**Example:** `ComfyUI_00123.png` → `00001-x7-00123.png`

## Features

- **Sort order** — process files in random order or by creation date before numbering them
- **Duplicate detection** — SHA-256 hashes each file; duplicates are renamed with a `dupeNNN` prefix instead of a counter
- **Folder history** — remembers the last 15 folders used, with a dropdown for quick re-selection
- **Cancellation** — a Cancel button appears while a run is in progress; already-renamed files are kept
- **Live log** — shows every rename (or skip) as it happens, auto-scrolling to the latest entry
- **Persistent settings** — last folder, sort order, and duplicate-check preference survive between sessions

## Requirements

- Windows 10 or later
- [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows Desktop Runtime)

## Building

```
dotnet build RenameSdImagesGui/RenameSdImagesGui.csproj
```

Or open the solution in Visual Studio 2022+ and build normally.

## Usage

1. Select a folder containing `.png` or `.jpg` SD output images (or type/paste a path directly).
2. Choose a sort order: **Random** shuffles the processing order so the counter doesn't reflect generation sequence; **Creation Date** numbers files oldest-first.
3. Optionally enable **Duplicate Detection** to flag SHA-256 duplicates with a `dupeNNN` prefix.
4. Click **Start Renaming**. A **Cancel** button appears during the run; clicking it stops processing after the current file — files already renamed are not reverted.

Files that don't match the expected `-NNNNN.ext` suffix pattern are skipped and noted in the log.

## Settings storage

Settings are saved to:
```
%LOCALAPPDATA%\RenameSdImagesGui\settings.json
```

## Dependencies

| Package | Version |
|---|---|
| CommunityToolkit.Mvvm | 8.4.2 |
| Ookii.Dialogs.Wpf | 5.0.1 |
