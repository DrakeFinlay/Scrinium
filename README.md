# Scrinium

A personal Windows desktop book tracker with offline reading history,
flexible shelves, statistics, bibliographies, and local recommendations.

Start with the [approved design](.docs/DESIGN.md) and
[implementation status](.docs/IMPLEMENTATION.md).

The offline tracker includes Calibre and Goodreads imports and optional online
book lookup, statistics, recommendations, and offline bibliography OCR.
Development uses synthetic fixtures. Cover Flow remains planned.

**Bibliographies → Add Bibliography** interprets pasted title–author lists and
supported notes, shows matching counts, and updates citation connections when
saved. Linked EPUB imports automatically analyze bibliography and numbered Notes
sections. Enable **Include single-source references** in the graph to inspect a
new bibliography. See the [bibliography guide](.docs/BIBLIOGRAPHIES.md).

**Statistics → Shame stats** shows owned unread books, remaining pages, recorded
spending and estimated reading hours. Adjust the reading-speed slider or switch
to physical copies only; both preferences save automatically. See
[how shame stats are calculated](.docs/SHAME-STATS.md), including missing-data coverage.

**Import shelf photos…** is an experimental offline OCR tool with editable text
and a reviewed find/add workflow for each book. Full shelf photos with decorated
or light-on-dark spines can produce unusable results. See the
[shelf photo guide](.docs/SHELF-PHOTOS.md). Read books appear purple with a
**Read** badge in bibliography connection graphs.

Stack: C#/.NET 10, WPF, and SQLite, consistent with the neighboring projects.
Personal profiles, downloads, models, backups, and build output stay outside Git.

## Build and launch

The repository is now **Scrinium**, formerly `personal-library-analysis`. Work
from `D:\Drake\git-projects\Scrinium` and use the shortcuts in that folder.
The application, executable, and shortcuts are named **Scrinium**.
Look for the green book chest surrounded by a gold halo in the app header,
window/taskbar icon, and normal/demo shortcuts. Close and reopen Scrinium to see
the updated logo; run `scripts/create-shortcut.ps1` once to update older shortcuts.
See [logo assets and maintenance](.docs/BRANDING.md).
The original checkout is archived under
`D:\Drake\git-projects\.old\personal-library-analysis`.

Requires Windows and a .NET 10 SDK. Scripts use an installed SDK, an optional
`.tools/dotnet/dotnet.exe`, or the existing sibling Anki Stats SDK. Set
`SCRINIUM_DOTNET` to choose an explicit SDK executable.

```powershell
.\scripts\check.ps1
.\scripts\build.ps1 -Publish
.\scripts\create-shortcut.ps1
.\scripts\launch.ps1 -Demo
```

`Scrinium - Demo.lnk` opens a persistent synthetic library under `.local/demo`.
The normal `Scrinium.lnk` opens your saved library. New installations use
`%LOCALAPPDATA%/Scrinium`. Existing installations automatically keep using
`%LOCALAPPDATA%/PersonalLibrary` when no Scrinium database exists, preserving
books, covers, bibliographies, settings, history, and backups in place. There is
no re-import or combining of profiles. **Settings → Open profile folder** shows
the location in use. Close old copies of the app before opening Scrinium.
Shortcuts rebuild current source
before launch and write build failures to `.tools/launch.log`. Close running copies
before publishing a replacement build. The published
`artifacts/Scrinium/Scrinium.exe` launches directly without an SDK.
Keep the accompanying binaries, notices, and license files together.

Regenerate shortcuts with `scripts/create-shortcut.ps1` after updating. It creates
**Scrinium** and **Scrinium - Demo** and removes the old generated shortcuts for
this checkout. Existing `PERSONAL_LIBRARY_DATA_DIR` and `PERSONAL_LIBRARY_DOTNET`
overrides remain supported for compatibility; use `SCRINIUM_DATA_DIR` and
`SCRINIUM_DOTNET` for new commands. Both profile overrides are cleared by normal
shortcut launch. Existing backup ZIP files remain compatible.

## Using the first build

My Books starts with **To read** in a compact text **Table**, loading the first
50 matching books. Choose a status on the far left, then a shelf or user-defined
to-read group above the table. **Show all books** loads the full filtered range.
It sorts by **To-read position** from 1 upward; **Descending** reverses the order.
The table shows **Date added** as well. Both fields can be edited in Book & editions.
When adding a new To read book, leave its position blank to use the next number
after the current highest position. Enter a number to choose its order yourself.
Removing a To read book, changing its status, or excluding it automatically
renumbers the remaining numbered list from 1. Existing gaps can be repaired with
**My Books → Renumber To-read order**, which verifies a backup before saving.
The order is preserved and blank positions stay blank.
**Covers** remains optional. See [library browsing and groups](.docs/LIBRARY-BROWSING.md)
for selection, sorting, and group-assignment steps.

In **My Books → To read**, open a book's **To-read reasons** tab to grade **Personal interest
to me**, **Feel obligated to read**, and **Wider Canon material** independently
by clicking one of five stars. Each click saves immediately; **Clear** returns
that reason to Unrated. Only the To read library shows sortable
**Interest**, **Obligation**, and **Canon** columns so you can compare why each
book is on your list. Other library views hide these columns and sort options;
books outside To read hide the rating tab while retaining saved grades.
These grades are separate from your overall book rating.
They adjust existing recommendation matches with weights **Interest 3,
Obligation 2, Canon 1**. Three stars is neutral; blank grades have no effect.
See [how recommendation grades are combined](.docs/LIBRARY-BROWSING.md#how-grades-affect-recommendations).

The visible title/author/ISBN search defaults to **Entire library**, including
books outside the selected status and beyond the first 50. Choose **Current
filters** to narrow search to your selected status, shelf, and group instead.
Clear the search to return to normal filtered browsing.

For older Goodreads imports, **Settings → Recover saved Goodreads order and
dates…** previews missing values retained in the saved export fields and fills
them after creating a verified backup.

The Home sidebar shows the ten most recently changed books across reading
statuses, newest save first. Select a title to open it. Imports and batch saves
also count as changes; excluded books are omitted.
Its panel fills the available height, with a fixed heading and an independently
scrolling list when the window is too short to show all ten books.

Open **Goals** in the top navigation to maintain **Reads for [year]**. Search by
title or author, then select **Add: [title]** to include a book from My Books.
For a missing title, use **+ Add a book** first. Each title appears once per year;
the same title can be planned in multiple years. Enter a year and select **Show
year** to review another year's list. Open a planned title to update its reading.
A completed reading dated in that year (including a year-only date or reread)
marks it complete. Undated history does not. **Remove from year** only removes
the plan entry and keeps the book and reading history. Plans save immediately.
The optional numeric **reading challenge** and **Save goal** are below the list
in Goals, independent of your chosen titles. Existing annual targets are kept.

In **Book & editions**, you can enter an ISBN with or without hyphens. For
**Download metadata**, `978-1433-58475-6` and `9781433584756` are equivalent.
The lookup accepts valid ISBN-10 and ISBN-13 values and ignores spaces and hyphens.
Each edition also has an optional **Publisher** field. You can enter it manually
or apply it with edition details from **Download metadata**.

In **Settings → Calibre library**, choose the folder containing `metadata.db`,
then use **Refresh / preview** and **Apply import**. Applying saves the folder for
future refreshes. The book editor's **Calibre** tab shows the source details and
links to ebook files in the original library. The app copies cover images into
the profile and leaves new books Unclassified.

In **Settings → Goodreads import**, choose the Goodreads library CSV. Review
the proposed updates and resolve uncertain matches before selecting **Back up
and import**. Goodreads takes priority for reading status, rating, review, and
its shelves. The app keeps Calibre links, ownership, covers, private notes, and
bibliographies. Books on `read-b4-goodreads` become undated completions.
If you also have a Goodreads account-data ZIP, select **Use reading dates from
Goodreads ZIP** before choosing the CSV. The app uses its reading sessions to
fill start dates and recover dated rereads for titles unique in the CSV.

In **My Books**, enable **Bulk edit**, select individual books or **Select all
shown**, choose a status or enter a shelf or group name, then apply. Changing filters
keeps only the selected books still in the results. Marking a book Read in bulk
leaves the date unknown when the book has no prior completion.

Use **Remove selected** in bulk edit to review removal from Scrinium
or both libraries. The combined action uses Calibre's trash and includes every
format in each selected Calibre entry. Close Calibre before confirming that
action. A personal-only removal skips the record on later Calibre refreshes.

Choose **Bibliographies → Import bibliography from EPUB…**, select a source
book, and choose an EPUB from anywhere on your computer. Analyze it, review the
citations and possible local matches, then save. The same action appears in the
book editor's **Bibliography** tab, with a linked Calibre EPUB filled in when
available. Saving creates a verified backup, retains the original EPUB, and
records the bibliography in Change history. **Browse EPUB citations** opens
search, sections, original citation text, and possible matches in My Books.
Your Markdown notes and online bibliography are preserved separately.

EPUB analysis also recognizes combined **Bibliography and Recommended Reading**
headings. Re-analyze an edition missed by an earlier build, then review and save
the extracted preview.

In **Bibliographies**, use **Import bibliography photos…** to scan page images
offline. Selecting photos starts automatic orientation detection, page/text-area
selection, straightening and recognition for the whole batch. **Adjust photo
areas…** is an optional manual retry. Review reconstructed notes and local matches
before saving. Several citations within one note and unresolved full notes remain
reviewable. Original photos, detected areas, rotation/layout and raw OCR evidence
are retained.
**Cited books in My Books** combines matching library titles from all saved
bibliographies and shows which sources cite them. See the
[bibliography guide](.docs/BIBLIOGRAPHIES.md) for steps and extraction limitations.

**Bibliographies → Connections & citation stats** opens an interactive citation
network of shared citations and their connecting source books. Click a shared
work in the left list to immediately update the graph; expand branches, trace paths, zoom, and inspect
the original evidence behind each arrow. **Repeatedly cited works** ranks titles
by distinct citing books and evidence passages across your saved bibliography
set, including cited works outside My Books. Identities are inferred unless reviewed; ambiguous
matches and separate parts/volumes are not silently merged.

**Discovery** finds works shared by multiple saved bibliographies, including
titles outside My Books. Choose specific source books to see their intersection,
inspect why a work appears, and open its graph or find/add it. The former
**Cited by books you enjoyed** section now lives in Discovery as a second view.
See the [Discovery guide](.docs/DISCOVERY.md) for ranking, filters and preferences.

Graph nodes use green for **In My Books**, blue for **Not in My Books**, and
amber for unresolved library matches. Select a connection, then **Review
attribution / dates…** to distinguish original-text references from later
editorial material or further reading and record original versus edition dates.
**Reviewed original-text citations only** filters the graph and statistics to
manually reviewed references without detected date conflicts. See the
[attribution review steps](.docs/BIBLIOGRAPHIES.md#review-attribution-and-publication-dates).

**Bibliographies → Review processed citations…** opens the interpretation layer:
separate references within notes, resolved short titles/`Ibid.`, locators and
edition details, unresolved references, and possible library matches. Use
**Review work identity…** to correct an identity, merge it into a reviewed work,
or exclude a false interpretation while preserving the evidence. See the
[citation processing guide](.docs/CITATION-PROCESSING.md) for the workflow and limits.

Add a book, enter its edition/page count/ownership, and save. Open Reading & history
to start it, record page/percentage progress, finish, reread, or mark it reference-only.
Use a blank date for undated reading history. Set shelves, ratings,
reviews, and private notes in the editor. Paste references in Bibliography to save
a Markdown document in the profile. Reading actions save immediately; other edits
save with Save & close. History dates also save with Save & close.

Select **Change history** at the bottom of a book's editor to inspect saved
before-and-after values for edits, status changes, readings/rereads, imports, and
bibliographies. Existing profiles get a verified migration backup and a starting
snapshot; earlier edit history cannot be reconstructed. See
[book change history](.docs/CHANGE-HISTORY.md) for coverage and backup behavior.

Settings provides light/dark modes, profile/backup folder access,
manual backup, and validated restore preview. Daily backups happen after changes;
14 daily and 4 weekly archives are retained. Manual/pre-restore archives are kept.
Backup errors are shown without discarding saved changes. Each backup includes the
database, covers, and bibliography files/revisions.

For isolated verification, set `SCRINIUM_DATA_DIR` to a folder under
`.local/` and confirm the TEST PROFILE banner. `--demo` seeds only an empty isolated
profile. Normal shortcut launch clears the override. Do not use personal imports as
test fixtures or commit them to Git.
