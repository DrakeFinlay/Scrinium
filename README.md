# Scrinium

Scrinium is a personal Windows desktop library and reading tracker. Keep books,
editions, reading history, reviews, shelves, purchases, and bibliographies on your
computer. Core tracking works offline; online metadata and bibliography lookups
are optional. The app uses C#/.NET 10, WPF, and SQLite.

## Open the app

From `D:\Drake\git-projects\Scrinium`, open **Scrinium** for your saved library or
**Scrinium - Demo** for a persistent fictional library. These repository shortcuts
build the current source before opening it. Close an already running copy before
rebuilding. The green book chest with a gold halo identifies both shortcuts.

New profiles use `%LOCALAPPDATA%\Scrinium`. Existing installations keep using
`%LOCALAPPDATA%\PersonalLibrary` when no Scrinium database exists. Profiles are
not moved or combined. **Settings → Open profile folder** shows the active
location. The demo uses `.local/demo` and displays **TEST PROFILE**.

For setup, direct package launch, profile overrides, backups, and troubleshooting,
see [Setup and profiles](.docs/SETUP.md).

## Find your way around

| Screen | What you can do | Guide |
| --- | --- | --- |
| **Home** | Update current readings, arrange reading sections, open recently changed books. | [Reading and goals](.docs/READING-AND-GOALS.md) |
| **My Books** | Search the entire library; browse Table or Covers; filter shelves/groups; edit books, editions and ownership; bulk edit and review duplicates. | [Library browsing](.docs/LIBRARY-BROWSING.md) |
| **Recommendations** | See up to ten To-read picks and ten physically owned unread picks, with evidence and your To-read priority grades. | [Recommendations](.docs/READING-AND-GOALS.md#recommendations) |
| **Discovery** | Find works cited by multiple saved sources or by books you enjoyed; inspect evidence and shared connections. | [Discovery](.docs/DISCOVERY.md) |
| **Bibliographies** | Paste references, extract EPUB bibliographies/notes, scan page photos, review citation identities and explore connection graphs. | [Bibliographies](.docs/BIBLIOGRAPHIES.md) |
| **Statistics** | Explore reading totals, format pies, annual charts, publication years, reading highlights, spending by purchase place/new/used, purchases and owned unread backlog. | [Statistics](.docs/STATISTICS.md) |
| **Goals** | Plan titles in a compact title/author list with yearly completion checkmarks, and set a separate numeric reading challenge. | [Annual plans](.docs/READING-AND-GOALS.md#plan-a-year-in-goals) |
| **Settings** | Change theme, preview Calibre/Goodreads imports, install an optional offline catalog, back up or restore. | [Imports](.docs/IMPORTS.md), [backups](.docs/SETUP.md#back-up-and-restore) |

## Start with a book

1. Choose **+ Add a book**. Search locally first; open an existing result, search
   Open Library when online, or choose **Enter manually…**.
2. Review **Book & editions** and choose **Save & close**. ISBN, cover, page
   count and ownership are optional. New manual books start **To read** and
   append to its numbered order when the position is blank.
3. Reopen the book and use **Reading & history → Start reading**. Log pages or
   percentages with **Save progress**, then use **Finish book** when complete.
   Dates can stay unknown; rereads keep separate reading records.
4. Save an overall rating in **Review & notes** to help train recommendations.
   While a book is To read, its separate **To-read reasons** stars save
   immediately and adjust existing matches: Interest ×3, Obligation ×2, Canon ×1.

**My Books** starts at **To read**, in a text table of the first 50 matches.
Filters and sorting cover the full library before that limit. The visible search
defaults to **Entire library**, bypassing status/shelf/group filters while text
is entered. Use **Current filters** to search within your chosen range, or
**Show all books** to load all matching results. Double-click a row or press Enter
to edit it. See the [browsing guide](.docs/LIBRARY-BROWSING.md) for ordering,
immediate stars, batch changes, covers and duplicate review.

Import existing libraries through **Settings**, with a preview and backup before
saving. [Calibre and Goodreads instructions](.docs/IMPORTS.md) explain source
priority, missing data and rereads. **Import shelf photos…** is a separate
[experimental OCR workflow](.docs/SHELF-PHOTOS.md) requiring individual review.

## What to expect

Reading data, copied covers, saved bibliography evidence and backups stay local.
An installed offline catalog is replaceable and separate from your profile.
There is no hosted account, ebook reader or multi-device synchronization.

Bibliography connections describe saved evidence. Purple marks local books with
Read status or completed readings; green marks other local books, blue external
works, and amber unresolved library matches. Identity review and original-author
attribution are separate. Online bibliography lookup searches Internet Archive;
it does not perform general web or AI research. See
[citation interpretation](.docs/CITATION-PROCESSING.md) for ambiguity and review.

Cover Flow, direct PDF bibliography extraction, quotation/vocabulary capture,
Anki integration, embeddings and broader catalog recommendations remain planned.
Shelf-spine OCR is experimental and missed most titles in the recorded real-photo
evaluation. Large-library performance and personal recommendation quality have
not been established by the synthetic checks.

## Build and maintain

Building and repository shortcuts require Windows and the **.NET 10 SDK**.
A published Windows x64 package runs without installing the SDK. From the
repository folder in PowerShell:

```powershell
.\scripts\check.ps1
.\scripts\build.ps1
.\scripts\build.ps1 -Publish
.\scripts\create-shortcut.ps1
.\scripts\launch.ps1 -Demo
```

The package is `artifacts/Scrinium/Scrinium.exe`; keep its accompanying files
together. Scripts use `.tools/` for SDK/package caches and `.local/` for isolated
data. Personal profiles, source libraries, models, downloads, backups and build
output stay out of Git. See [development and isolated checks](.docs/SETUP.md#build-and-isolated-verification)
and [logo maintenance](.docs/BRANDING.md).

[Implementation status](.docs/IMPLEMENTATION.md) summarizes current capabilities,
validation and gaps, followed by the historical delivery log. The
[approved design](.docs/DESIGN.md) records intended behavior and later work;
it is not a list of fully delivered features. [AGENTS.md](AGENTS.md) contains
repository contribution rules.
