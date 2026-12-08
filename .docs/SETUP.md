# Setup, profiles, and backups

[App overview](../README.md) · [Reading and goals](READING-AND-GOALS.md) · [Imports](IMPORTS.md)

## Choose a launch method

| Method | Requirements and result |
| --- | --- |
| Repository **Scrinium** shortcut | Windows and .NET 10 SDK. Publishes current source, then opens the normal library. |
| Repository **Scrinium - Demo** shortcut | Same build requirements; opens persistent fictional data under `.local/demo` with **TEST PROFILE**. |
| Published `artifacts/Scrinium/Scrinium.exe` | Self-contained Windows x64 package; no SDK required. Opens the normal library unless a profile override is set. |

Close any running copy before rebuilding or publishing its package. Keep all
files in the published folder together, including notices and licenses. The
repository shortcuts rebuild before launch; a copied package uses the version
last published into it.

From the repository folder, run `scripts/create-shortcut.ps1` to create or refresh
the two shortcuts after moving the checkout or changing icons. The script
removes only the legacy generated shortcuts belonging to this checkout.

## Find your saved library

New installations use `%LOCALAPPDATA%\Scrinium`. If its
`profile/personal.sqlite` does not exist but the old
`%LOCALAPPDATA%\PersonalLibrary\profile\personal.sqlite` does, Scrinium opens
that original profile in place. When both databases exist, Scrinium takes
precedence. It never combines the two libraries automatically.

Open **Settings → Open profile folder** to see the folder actually in use.
Its parent contains `backups/` and optional `resources/`:

```text
<data root>/
  profile/
    personal.sqlite          books, readings, settings and change history
    bibliographies/          saved text, revisions and extracted citations
    sources/                 retained bibliography evidence
    covers/                  local cover images
    ...                      citation reviews, identities and other metadata
  backups/                   complete profile ZIP snapshots
  resources/
    open-library.sqlite      optional replaceable catalog index
```

App settings live in `personal.sqlite`; there is no active `settings.json`
configuration file. Calibre ebook links still point into the original Calibre
library. A profile backup does not copy that entire library or the optional
catalog index. EPUBs explicitly retained as bibliography evidence are included.

Use **Settings → Light mode** or **Dark mode** to change the saved theme. The
logo uses the same artwork in both themes. Only one app instance may open a
given profile for writing; separate normal and isolated profiles can coexist.

## Back up and restore

1. In **Settings → Backup & restore**, select **Create backup now**. Wait for
   **Backup complete**, then use **Open backups folder** to find the ZIP.
2. Keep a copy somewhere separate from this computer when you need protection
   against disk loss. The app's normal backup destination is local.
3. To restore, select **Preview and restore backup…** and choose a Scrinium
   backup ZIP. The app validates its checksums and database before showing its
   creation time, book count and file count.
4. Confirm replacement of the active profile. A pre-restore backup preserves
   the current state first. Restoration replaces the library with that snapshot;
   it does not combine the two. A failed validation preserves the working profile.

Backups contain the profile database, settings, change history, covers, Markdown
revisions, retained source evidence and citation review/identity metadata.
Automatic daily and weekly snapshots run after saved book changes; the app keeps
14 daily and four weekly archives. Manual and pre-operation backups are retained.
This is change-triggered backup, not a timer running while the app is closed.
Automatic-backup failures appear in the app's bottom status message even when
the book changes were saved successfully.

## Build and isolated verification

Run these commands in PowerShell from the repository folder:

```powershell
.\scripts\check.ps1
.\scripts\build.ps1
.\scripts\build.ps1 -Publish
.\scripts\create-shortcut.ps1
```

The first command runs executable checks with synthetic data under `.local/`.
The second builds Release; `-Publish` creates the self-contained package.
`scripts/launch.ps1 -BuildOnly` publishes without opening the app.

The scripts accept `SCRINIUM_DOTNET` for an explicit .NET 10 SDK executable,
then try the local `.tools/dotnet/dotnet.exe`, the neighboring Anki Stats SDK,
and an installed `dotnet`. Restore/build can need NuGet access. Tool and package
caches stay in ignored `.tools/`.

For the normal fictional demo, use `scripts/launch.ps1 -Demo`. It seeds only an
empty profile and retains later demo edits. For a separate disposable session,
set an override and launch the published executable directly:

```powershell
$env:SCRINIUM_DATA_DIR = Join-Path (Get-Location) '.local/documentation-demo'
try {
    & .\artifacts\Scrinium\Scrinium.exe --demo
} finally {
    Remove-Item Env:SCRINIUM_DATA_DIR
}
```

Confirm **TEST PROFILE** in the title and banner and check the path in Settings
before entering test records. The override names a data root, not its `profile`
subfolder. **Normal repository launch clears both profile overrides**; use the
direct executable for a custom isolated path. Legacy
`PERSONAL_LIBRARY_DATA_DIR` and `PERSONAL_LIBRARY_DOTNET` remain accepted;
the corresponding `SCRINIUM_` variables take precedence.

## If the app does not open

- For a repository shortcut build failure, close running copies and inspect
  `.tools/launch.log`. Run `scripts/build.ps1 -Publish` to see the build error.
- For a profile-lock error, close another copy using that same profile and retry.
- If an expected library is absent, inspect **Settings → Open profile folder**
  and any direct-launch environment override before importing or restoring.
- Internet failure does not prevent manual entry or saved-library browsing.
  Online searches, new cover downloads and uncached exchange rates need access.

The repository was renamed from `personal-library-analysis` to Scrinium. The
former checkout is archived at
`D:\Drake\git-projects\.old\personal-library-analysis`; use the Scrinium checkout
and its shortcuts for current development.
