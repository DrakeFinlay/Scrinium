# Implementation status

Implementation authorized November 3, 2026. The user accepted the design and its
proposed defaults. The overview below describes the consolidated app as of
December 8, 2026. The delivery entries that follow are historical: their counts,
old interfaces and validation results describe that change at that time, and
later entries can supersede them. One-time assisted personal-data operations do
not imply equivalent automatic app features.

## Current app at a glance

| Area | Available now | Guide |
| --- | --- | --- |
| Reading and planning | Home sections, reading/reread history, pages/percent progress, exact/year-only/unknown completion dates, reviews/notes, yearly title plans and numeric challenge. | [Reading and goals](READING-AND-GOALS.md) |
| My Books | First-50 Table and Covers, whole-library search, status/shelf/group filters, numeric To-read order/repair, independent reason stars, batch edits, editions/ownership, duplicate review and covers/MSRP lookup. | [Library browsing](LIBRARY-BROWSING.md) |
| Imports and lookup | Previewed Calibre/Goodreads reconciliation, optional Goodreads session ZIP and recovery, Open Library lookup and an optional local reference index. | [Imports](IMPORTS.md) |
| Recommendations | Two ten-pick sections based on rated completed books, author/topic matches, physical ownership and weighted To-read reasons; one-year snooze and dismissal. | [Recommendations](READING-AND-GOALS.md#recommendations) |
| Bibliographies and Discovery | Pasted text, EPUB bibliography/notes extraction, offline page OCR, saved online evidence, citation interpretation/identity/attribution review, shared/full graphs and citation-based reading leads. | [Bibliographies](BIBLIOGRAPHIES.md), [Discovery](DISCOVERY.md) |
| Statistics | Lifetime pages, distinct read-title/owned-copy format pies, annual books/pages, publication-year chart, reading highlights, purchase scopes/currencies, spending by place/new/used, owned unread backlog and reading-time estimates. | [Statistics](STATISTICS.md) |
| Storage and launch | Local SQLite schema 2, saved change history, profile locks, checksummed backup/restore, light/dark theme, self-contained Windows package, normal/demo shortcuts and Scrinium logo. | [Setup](SETUP.md), [change history](CHANGE-HISTORY.md), [branding](BRANDING.md) |

Stage A's original core has been delivered and expanded. Stage B's imports,
statistics and bibliography work are partly delivered; words/stack estimates
and quotation/vocabulary capture remain open. Stage C has an explainable local
baseline and reason weighting; embeddings, review interpretation and broader
catalog recommendations remain open. Stage D has table/cover browsing, EPUB/photo
extraction and inferred citation graphs; Cover Flow, direct PDF extraction,
external Markdown watching, broader identities/graph export and Anki remain open.
Shelf-photo OCR is experimental and its recorded whole-shelf evaluation missed
most titles. The optional production-sized catalog, 10,000-book performance,
high-DPI sweep and personal recommendation quality remain unvalidated.

Most recent application validation: branch consolidation passed **412 synthetic
checks**, a **zero-warning/error Release build**, and **Windows x64 publish**.
Feature entries below record their isolated TEST PROFILE UI checks. Documentation
maintenance is recorded separately and does not imply that app checks or UI tests
were rerun.

## Historical delivery log

The following entries preserve the development and assisted-operation record.
Use the guides above for current instructions and the final limitations section
for remaining work.

## Implemented in the first build

- C#/.NET 10 WPF app with Core, Infrastructure, App, and executable Checks projects.
- Reading-focused Home, annual book goal, ordered reading/read-next lists, recent
  to-read additions, basic searchable library with status/shelf/excluded filters.
- Work identity, editable editions, selected edition, per-edition ownership/pages/
  cover/language/ISBN, whole-star ratings, review/private notes, flat shelves.
- Independent reading/rereading records, page/percentage progress, dated/undated
  completion, partial/DNF outcomes, reference-only status, and editable history dates.
- Local SQLite schema version 1. Book aggregates are stored as versionable JSON
  documents keyed by work ID; settings are stored in a separate SQLite table.
  Relational catalog/search/citation tables can follow as integrations require.
- Markdown bibliography files, initial-paste retention, revisions, atomic replacement,
  and hash checks protecting external edits. No parser/model required to save text.
- Daily/weekly checksummed ZIP backups, consistent SQLite snapshot, validation/
  preview, pre-restore backup, and staged replacement. Profile lock prevents a
  second app instance from writing the same profile.
- Reproducible random synthetic profile (18 fictional works), distinct test banner,
  isolated data override, build/publish/check/launch scripts, and shortcut creation.

## Stage A browsing update

- Read next and Recently added on Home show cover thumbnails. Read next still
  supports reordering with the arrow buttons beside each book.
- My Books offers List and Covers. Both share the search and filters and open
  the same book editor. The view choice lasts for the current app session.
- All views use the selected edition's local cover, with a placeholder for books
  without a usable image.
- The 33 checks and Release build passed. In an isolated Windows demo, verified
  sidebar thumbnails, opening and reordering books, and keeping a search when
  switching between List and Covers. The active app held the standard publish
  folder open, so the updated preview was packaged under `artifacts/CoverPreview`.

## Calibre connection and bulk editing

- Settings saves the Calibre folder after applying a preview. The importer reads
  the local SQLite catalog in a read-only transaction, copies covers into the
  profile, and links existing ebook files. The Calibre tab displays source series,
  publisher, identifiers, tags, and comments. Calibre tags stay separate from
  personal shelves. Missing page counts remain blank.
- Refresh matches Calibre's library and book UUIDs, previews source changes, and
  retains absent source records. Local changes to imported fields and reading
  history survive refresh. Applying saves records together after a pre-import backup.
- My Books supports bulk status and shelf changes in List and Covers. Changing
  filters drops selections outside the results. New Calibre records start as
  Unclassified, with explicit manga or comic records available under exclusions.
- The first authorized import added 376 records to the normal profile on November
  9, 2026, including 364 local cover copies and 376 ebook links. One record was
  excluded by its Manga tag. A repeat preview reported all 376 unchanged, and the
  source database hash matched before and after the operation.
- Verified preview and apply and bulk Read in an isolated Windows profile with
  synthetic Calibre data. The synthetic checks cover reconciliation, metadata
  precedence, file path bounds, backup creation, and undated classification.

## Stage A validation

The final check run passed 33 focused checks, including reread/edition identity,
annual attribution, progress bounds, external Markdown conflicts, backup round-trip,
corrupt/unsafe backup rejection, second-writer locking, and 14-daily/4-weekly
retention. A self-contained Windows x64 Release package built successfully.

Windows UI verification used `.local/ui-preview` only. Confirmed Home renders the
synthetic reading cards; editing/saving page progress updates Home and survives
relaunch. Added a new fictional book and started its reading through the UI.
Verified light/dark Home and Settings, dark library status filtering, and editor
controls. Corrected primary-button contrast, derived-window themes, dark selected
tabs/dropdowns, and edition display labels. No personal sources were read or imported.

The published build and package license notices are local under ignored
`artifacts/Scrinium`. Repository-root normal/demo shortcuts were generated.
A Windows GitHub Actions build/check workflow is included but has not run remotely.

## Library cleanup and EPUB bibliography prototype

- My Books uses visible status toggles and a separate shelf dropdown. Covers
  toggle selection during bulk edit and open details during regular browsing.
- Bulk removal can remove entries from Scrinium alone or also send their
  entire Calibre book folders to Calibre's trash. Combined removal requires a
  selection from one Calibre library. The app previews and rechecks the selected
  source IDs, folders, and formats and backs up the profile before removing records.
  Scrinium-only removal suppresses future imports of the same Calibre ID.
- The EPUB prototype browses extracted citations by section and text search.
  Possible local matches use normalized title and author evidence. Editable
  Markdown is stored separately. The Dominion EPUB yielded 411 bibliography
  entries across General, Antiquity, Christendom, and Modernitas. All 411 were
  saved on Dominion in the normal profile. This prototype extracts dedicated
  bibliography sections. Endnotes and inferred citation relationships remain
  separate.
- All 47 checks passed. The installed Calibre CLI moved both formats of a
  disposable book to trash, and the app removed its local record. A stale
  format preview was rejected. The isolated Windows build verified cover
  selection, status filtering, the removal warning, and citation browsing. The
  updated Windows app was published to the regular launcher folder.

## EPUB bibliography batch

- Reviewed 229 linked EPUBs and saved 34 new bibliographies and further-reading
  lists with 8,157 entries. The Bibliographies page now includes these 34 books
  and Dominion. The batch verifies the source EPUB hashes, validates a profile
  backup before each write batch, and checks that existing bibliographies and
  editable notes are preserved.
- The reader recognizes styled bibliography headings and reference entries,
  bounds extraction to the relevant sections, and resolves common named HTML
  entities locally. Nonstandard sections were reviewed against their EPUB
  layouts. The image-only bibliography in The Life and Death of Yukio Mishima
  was transcribed with offline OCR and checked against the seven source images.
  Automated extraction handles text sections. Chapter endnotes without a
  dedicated bibliography remain separate.
- All 115 executable checks passed. The Release build and Windows publish
  succeeded.

## Online lookup, sorting, and bibliography preview

- Download metadata in Book & editions searches Open Library by ISBN, title, or
  author. ISBN lookup removes spaces and hyphens before validating ISBN-10 and
  ISBN-13 values. Results show work and available edition details, with a preview
  of the selected cover. Edition fields are preselected for an exact ISBN hit.
  Title and author results let the reader opt in to the displayed edition fields.
  A chosen cover is copied locally when the book is saved. Existing covers are
  kept by default.
- My Books sorts List and Covers by title or displayed author in either direction.
  The current search stays in place for the session when closing a book refreshes
  the library.
  Starting a reading records no progress event. The update field starts at zero
  and shows the last recorded value and unit after the first update.
- The Bibliography tab shows scrollable Markdown generated from the saved EPUB
  citations alongside the reader's separate editable Markdown. The optional
  citation browser displays authors next to titles and looks up individual
  citations online. Those lookup results are suggestions.
- The first lookup adapter uses the Open Library
  [Search API](https://openlibrary.org/dev/docs/api/search),
  [Books API](https://openlibrary.org/dev/docs/api/books), and
  [Covers API](https://openlibrary.org/dev/docs/api/covers). Requests run when
  the reader searches or selects a result in the online lookup dialog. Applied
  metadata, provider IDs, and copied covers are stored with the saved book.
- All 53 checks passed. The Windows test profile showed the generated Markdown
  beside the existing notes, a citation author in the browser, and a reading
  started with no progress logged. A live ISBN search in the citation dialog
  returned edition details and a cover. Live title and edition requests were
  also checked against Open Library.

## Goodreads CSV import

- Settings opens a Goodreads CSV preview with additions, updates, unchanged
  entries, exclusions, pre-Goodreads undated mappings, and skipped rows.
  Existing Goodreads IDs, equivalent ISBNs, and unique exact title-and-author
  matches can reconcile automatically. Weaker matches and potential duplicates
  are held for review. A different ISBN on a matched work keeps both editions.
- Goodreads takes priority for status, rating, review, and its shelves. Local
  notes, bibliographies, Calibre files, covers, ownership, and separate reading
  records survive. The legacy shelf maps to undated history and stays in the
  stored source fields. Manga and comics identified by explicit shelves remain
  excluded. A Read Count alone cannot reconstruct individual rereads.
- Calibre refresh updates its own source snapshot while keeping the Goodreads
  title, author, and ISBN-matched edition fields supplied by the export.
- Applying a current preview makes a pre-import backup, then saves updates and
  the last import report in one transaction. The app keeps source columns and
  skipped rows locally. An unchanged export can be previewed repeatedly without
  creating books, editions, or history entries again.
- All 66 checks passed, and the Release build was published. The Windows test
  profile previewed and imported five synthetic records, skipped two duplicate
  IDs, and displayed the completed import report.
- Settings can also use reading sessions from a Goodreads account-data ZIP
  alongside the library CSV. The ZIP supplies dates and rereads while the CSV
  supplies the book identities and shelves. Archive sessions are matched by
  exact title within the CSV. When titles repeat, a unique matching finish date
  can identify the correct row. Ambiguous sessions are flagged and skipped.
  Legacy completions stay undated, and partially
  read or abandoned books keep their Goodreads status. The Japanese to-read
  shelf keeps its name and also maps to To read.
- The authorized personal import ran on November 16, 2026 with pre-import
  backups. A repeat preview found no additional automatic changes and kept
  uncertain matches available for review. The 70 checks and Windows Release
  build passed.

### Reread recovery

- Reconciled all nine repeated titles in the account archive. Restored missing
  readings for seven titles and verified two complete histories already stored.
  Consolidated the two local Frankenstein records and matched both dated readings
  to their Goodreads editions while preserving the Calibre edition. Removed
  the contradictory undated Odyssey completion from the To read record.
  Verified a profile backup before writing and rechecked the saved history.
- The importer no longer creates a completion on a To read or currently reading
  record from Read Count alone. Distinct archive sessions can preserve unknown
  dates and year-only finishes for completed books. Year-only finishes count
  in the known year and are identified separately outside the exact-date
  scatterplot. The reading editor accepts a year-only finish on a completion.
- Verified that the saved Frankenstein readings produce both publication
  scatterplot points and a repeat recovery finds no remaining changes. All
  133 executable checks passed. The Release build and Windows publish succeeded.

## Library cleanup and lookup-first entry

- **Add a book** opens search before the editor. Local search lists My Books
  first and then results from the installed reference catalog. Search Open
  Library offers the online database. A result can reopen an existing book
  or prefill title, author, edition information, and an available selected
  cover. Manual entry is available from the search window.
- **My Books → Review duplicates** flags shared ISBNs, Open Library identities,
  and normalized title-and-author pairs. Bulk edit can also review two
  manually selected books. A confirmed merge retains both editions and their
  reading records, combines shelves and notes, and keeps a Calibre link and a
  Goodreads link when both are present. It creates a pre-merge backup.
  Pairs with two links from the same provider, two active readings, conflicting
  Open Library work IDs, or two sets of bibliography files require separate
  review. Keep the record with the bibliography when only one has one.
- Book covers fall back to another locally covered edition if the selected
  edition has no usable image. Calibre refresh can recopy a missing cover
  even when its metadata is unchanged. Use **Missing local cover** to find
  books without a cover file and **Use cover only** in metadata lookup to add
  art without changing the book's title or edition details.
- **Settings → Offline Open Library catalog** builds a separate SQLite index
  from the Open Library Authors and Editions dumps. It searches locally by
  title, author, and ISBN. **Preview ISBN matches** offers a backed-up update
  of missing edition IDs and page counts where the ISBN is unambiguous and
  title and author agree. Book cover images are fetched individually on
  request. Catalog builds are cancellable and publish the index after it
  finishes. [Open Library data dumps](https://openlibrary.org/developers/dumps)
- All 78 synthetic checks passed. The Windows test profile verified lookup
  from the offline index, prefilled metadata, saving the book, and reopening
  the existing record from a repeat search. The self-contained Windows
  Release package was published. The full production-sized dump remains
  untested and uninstalled. Personal cleanup decisions are pending review.

## Open Library search and Goodreads catalog cleanup

- A full title that yields zero Open Library results gets one retry with the
  subtitle removed. The lookup dialog names the search source and shows when
  it retried the main title. Live Open Library returned zero for the supplied
  full title, two results for “Millennial Nuns,” and an edition for the
  paperback ISBN 9781982158033.
- Goodreads rows explicitly identified as manga or comics are skipped and
  recorded in the import preview and report. Earlier imports with the same
  evidence are surfaced only as excluded records. Rows without explicit
  evidence can still require manual classification.
- Duplicate review ignores excluded records and pairs with conflicting
  volume numbers. It recognizes trailing Goodreads series annotations such
  as `(1Q84, #1-3)` and displays covers for visual comparison.
- **My Books → Find Goodreads covers** lists active Goodreads books without
  a local cover. It searches one chosen book at a time and saves the reader's
  selected art locally. For an ISBN match without a metadata cover URL, the
  app can try the Open Library Covers API directly by ISBN. Goodreads import
  does not supply cover images, and this workflow does not fetch covers in bulk.
- All 82 synthetic checks passed. The Windows Release build and publish succeeded.
  The isolated Windows profile showed the Goodreads cover queue and kept explicitly
  tagged manga outside it and the normal library.

## Edition publishers

- **Book & editions** has an optional publisher field for each edition.
  Applying edition details in metadata lookup includes the publisher when
  Open Library supplies it.
- Calibre and Goodreads can supply publishers. Existing linked editions can
  recover publishers from source metadata already saved in the profile. The
  offline catalog's ISBN match preview can fill missing publishers. Imports
  and bulk catalog matches preserve entered or explicitly cleared values.
- All 84 synthetic checks and the Windows Release build passed. In the
  isolated Windows test profile, a manually entered publisher was saved and
  displayed again after reopening the edition.

## Currently Reading sections

- Home includes a **Daily Reads** section by default. Existing active books
  start under **Other books**. Use **Move to section** on a book card to change
  its group, and use **Move up** or **Move down** to order books within that group.
- **Manage sections** creates, renames, reorders, and removes sections. Removing
  a section returns its books to **Other books**. Assignments persist across
  rereads and stay with the active reading when duplicate books are merged.
- All 93 synthetic checks passed. The Release build and self-contained Windows
  publish succeeded. In the isolated Windows test profile, verified that moving
  a book into Daily Reads preserved its displayed progress and saving a custom
  section added it to Home.
- Double-clicking a Currently Reading card opens that book's editor. In the
  isolated Windows test profile, verified opening by title and cover and using
  the Move down button. All 93 synthetic checks and the Release build passed.
- Currently Reading covers are 25% wider and taller (125 × 185). Verified
  the larger covers and visible card controls in the isolated Windows test
  profile. All 93 synthetic checks and the Release build passed.

## Shelf autocomplete

- The book editor suggests existing shelf names as you type. Matching ignores
  case and shows names that start with the entered text first. Click a match or
  select it with the arrow keys and Enter. Each comma-separated entry can be
  completed independently, and the field still accepts new shelf names.
- All 93 synthetic checks and the Release build passed. In the isolated Windows
  test profile, `chr` suggested `Christian`, and `HIS` matched `history`.
  Keyboard and mouse selection preserved the other shelves, and the saved list
  persisted after reopening the book.

## Goodreads rating recovery and first recommendations

- **Settings → Recover Goodreads ratings** previews a ratings-only update using
  the Goodreads library CSV and the account-data ZIP. For archive ratings it
  requires a unique title in each source and a unique existing Goodreads ID
  link. It shows unmatched titles, preserves existing ratings, and backs up the
  profile before saving. A valid CSV rating continues to take precedence on a
  regular Goodreads import. Blank and zero-star CSV values preserve saved stars.
- The authorized normal-profile recovery added 489 ratings. The library CSV
  supplied zero positive ratings. The ZIP supplied 508 whole-star ratings, of
  which 19 had no unique linked book. Verified a pre-import backup, preservation
  of other book fields, and zero additional changes on a repeat preview. My Books
  displays saved ratings in List and Covers.
- The first **Recommendations** view ranked unread To read books from completed books' ratings,
  shared authors, personal shelves, and Calibre tags. It puts more weight on
  authors, reduces the influence of sparse evidence, uses up to three signals,
  and shows the reasons for each positive match. Low ratings can lower a match.
  Excluded books contribute neither candidates nor evidence.
- All 102 synthetic checks, the Release build, and the self-contained Windows
  publish passed. The isolated Windows profile showed ranked books, explanations,
  the ownership filter, saved stars in My Books, and unmatched titles in the
  ratings preview. The initial local ranking
  found positive evidence for 81 of 197 candidates in the normal library.

## Recommendations overview

- **Top picks from To read** shows up to five cover tiles ranked by the existing
  rating-based score. **Owned and unread** shows up to five picks based on edition
  holdings and also considers unclassified books. It prefers picks outside the
  first row. Each tile opens the book editor and shows its ranking evidence on
  hover. Per-shelf recommendations and offline catalog discovery remain planned.
- The normal library returned five distinct picks per row. The isolated Windows
  profile rendered both cover rows and opened the selected book. All 104 synthetic
  checks and the Release build and publish passed.

## Library view and recommendation feedback

- **My Books** keeps its search, filters, sort order, selection, and scroll
  position while opening or closing a book. **Refresh library** reloads the saved
  records and keeps the current view. Reopening a book reads its latest saved
  details even before refreshing the library results.
- **Merge two books** opens two independent searches seeded from the current
  library query. A selected pair can use the existing merge review and backup
  workflow even when automatic duplicate detection never suggested the pair.
- Recommendation scoring gives less weight to sparse author evidence. Each row
  shows at most one title per known author. The same profile that previously
  showed six Murakami books returned two across the ten picks after the change.
- **Not now** pauses recommendations for a title for one year. **Not interested**
  removes it from To read and Read next where applicable and suppresses future
  recommendations while keeping the book and holdings. Goodreads refresh keeps
  the local preference. Deliberately adding the title to To read clears dismissal.
- The isolated Windows profile verified saved editor closure and manual refresh
  with an active query, status filter, and scrolled results. It also verified both
  recommendation actions, persistence after relaunch, and the manual picker
  through the merge review. All 109 synthetic checks and the Release build and
  publish passed.

## Expanded recommendation sections

- **Top picks from To read** and **Owned and unread** now show up to ten picks
  each, arranged five covers per row. The author limit applies across each full
  section. The isolated Windows profile showed ten picks in each section. All
  109 synthetic checks, the Release build, and the Windows publish passed.

## Responsive recommendations and Statistics

- Recommendations shows ten covers across when the usable width reaches 1,800
  device-independent pixels and five across in smaller windows. Verified both
  layouts in the isolated Windows profile, including the maximized 3,440-pixel
  display.
- Statistics shows lifetime pages, books completed per year, pages per year, and
  original publication year versus completion date. Page totals use the edition
  recorded for each completed reading. Annual charts count rereads separately
  and show missing page counts. Lifetime pages include undated completions with
  known page counts. The scatterplot discloses omissions for unavailable dates
  and original publication years and shows solid, unnumbered dots at the saved
  coordinates.
- Selecting a year shows the contributing reading records. Selecting a dot
  opens its reading in the editor's Reading & history tab, or lists the readings
  when several share that exact coordinate. Verified the dots and both click
  paths in the isolated profile. All 114 synthetic checks, the Release build,
  and the Windows publish passed.

## Full-screen publication-year chart

- The chart uses denser publication-year grid lines and a labeled BCE/CE
  divider. Completion dates show annual and half-year grid lines when space
  permits.
- Double-click the chart or select Full screen to open the borderless view.
  The mouse wheel zooms the publication-year axis around the pointer. The
  completion-date range, grid, and horizontal positions stay fixed. Reset
  zoom restores the full publication range. A single click still opens the
  readings at a dot.
- In the isolated Windows profile, verified that the full-screen chart fills
  the 3,440 × 1,440 display, wheel zoom moves only the publication-year axis,
  and returning to Statistics keeps the original scroll position. All 126
  checks passed, and the Release build and Windows publish succeeded.

## Reading highlights

- Statistics lists up to five most-read author credits by completed readings,
  breaking ties alphabetically. Favorite authors are ranked by average stars
  and require at least 4.5 stars across two or more distinct rated, completed
  books. Rereads count toward completed readings and each work contributes one
  current rating. Author grouping uses the saved credit with case and whitespace
  normalized.
- The oldest book uses the original publication year, including BCE years.
  The longest and shortest books use the known page counts of the editions
  actually read. Undated completions are eligible. Each book opens its reading
  record.
- All 129 checks passed. Verified the five highlights and the reading link
  with the isolated Windows test profile. The Release build and regular
  Windows publish succeeded.
- The top-five ranking and minimum 4.5-star average were verified in the
  executable checks. All 130 checks passed.

## Bibliography reader, image OCR, and cited recommendations

- Bibliographies opens a dedicated reader from a title-and-author list. The
  list keeps its scroll position when a reader closes and uses two columns
  below 1,450 available device-independent pixels and three at that width or
  above.
- Add Bibliography lets the reader choose a source in My Books, paste text,
  or scan one or more photos with Windows OCR using the installed profile
  language. Scanned text is editable before save. The profile retains the
  original images by SHA-256 and the existing Markdown revision history. EPUB
  citations and editable text remain independently accessible.
- Cited by books you enjoyed shows up to ten works cited by books rated four
  or five stars with a completed reading. It uses structured EPUB citations
  and recognizable book references in pasted or scanned text. Picks show their
  sources, can be looked up or added through the regular add-book flow, and
  support Not now and Not interested. Ambiguous or unrecognized plain text
  stays available in the reader.
- In an isolated Windows profile, verified both column counts, direct reading
  and return to a scrolled list, navigation from a recommendation to its
  citation, and scanning and saving a synthetic page image. All 118
  executable checks passed. The Release build and Windows publish succeeded.

## Online bibliography lookup

- Find Bibliography Online searches public Internet Archive editions by title
  and author or ISBN. The reader chooses an edition, previews its bibliography,
  and explicitly saves it to the source book. The workflow reads a public EPUB
  or a recognizable section of the archive's OCR text. It skips restricted
  records and private files. Results require bibliography text.
- Saved online bibliographies retain the edition and download links, content
  hash, retrieval date, and extracted reference text. They are accessible
  offline and stored alongside any local EPUB bibliography and editable
  Markdown. Identifiable book citations can contribute to recommendations.
- The scan fallback depends on visible section headings and recognizable
  citation formatting. Missing downloads, image-only scans, and PDFs without
  public scan text may have no importable bibliography.
- All 124 executable checks and the Release build passed. Verified live
  Internet Archive search, preview, save, and reopening in an isolated Windows
  profile using a public scan of Books and Their Makers During the Middle Ages.
  The Windows build was published to the regular launcher folder after closing
  the running app. The published application assembly matches the verified
  test build.

## Collection categories and comic removal

- Music book and Photography / art book are available in an individual book's
  Reading & history tab, the My Books filters, and bulk edit. They preserve
  ownership, metadata, and any previous reading records. These categories and
  Reference only stay out of reading counts and recommendation evidence.
  Goodreads refresh preserves the two new local categories.
- Reviewed and removed 191 comic and manga records from Scrinium,
  including 8 without the existing exclusion flag. Verified the pre-removal
  backup, checked that the 761 remaining book records were identical, and
  reran the candidate audit. The operation used Scrinium-only removal.
  Goodreads and Calibre refreshes honor source IDs recorded on removal.
  Calibre also skips new records with explicit comic or manga evidence.
- All 135 checks passed. Verified the category filters and bulk menu in the
  isolated Windows profile. The Release build and regular Windows publish
  succeeded.

## Library purchase tracking

- Book & editions saves optional MSRP, price purchased, vendor, and new/used
  condition per edition. MSRP and price paid support independent CAD, USD,
  JPY, and EUR currencies. A recorded zero and a blank remain distinct.
- Statistics shows recorded MSRP and spend in CAD, plus condition and vendor
  pies by edition count. It reports missing values and foreign prices awaiting
  conversion. Each total shows its average per included edition when available.
  Bank of Canada exchange rates are dated, refreshable, and cached
  in the profile for offline use. Converted spending uses the displayed snapshot.
- All 139 checks passed, including mixed currencies, offline rate reuse, vendor
  grouping, and persistence. In the isolated Windows profile, verified the CAD
  totals and both pies, then saved a vendor edit and confirmed it updated the chart.
  The Release build and regular Windows publish succeeded.

## Physical copies, sales, and lifetime purchases

- Book & editions supports multiple physical copies of the same edition. Each
  copy has its own optional purchase year, price, currency, vendor, condition,
  Sold physical copy checkbox, and optional sale proceeds with currency.
- Existing purchase fields remain readable. Recording an existing physical
  purchase as sold or adding another copy preserves the original purchase in
  copy history. The final physical sale clears physical ownership and retains
  ebook or audiobook ownership.
- Purchase Statistics has Lifetime and Current library tabs with scoped MSRP,
  spending, averages, and vendor/condition pies. Lifetime includes sold copies
  and reports proceeds separately. Edition MSRP applies to each physical copy.
- All 142 checks passed. The Release build and regular Windows publish succeeded.
  In an isolated TEST PROFILE, verified both statistics tabs, saved a sale with
  proceeds, added and saved a repurchase, and marked an existing purchase sold
  with unknown proceeds. Read back the saved records to verify prices, copy
  history, and digital ownership.

## Published covers and sourced MSRP

- My Books offers Find covers and MSRP for batch lookup, cancellation, review,
  and saving completed results. Google Books, Open Library, publisher pages,
  and BookPal supply published images or explicit print list prices.
- Each enriched edition records source URLs, matched ISBNs, alternate-cover
  status, and whether MSRP is estimated from a comparable print edition.
  The editor shows MSRP evidence and purchase statistics disclose estimated
  items. Existing values and books changed since a search are preserved.
- Created and verified a full live-profile backup before research, then made
  another verified backup before applying results. Reviewed downloaded covers,
  including interior-page replacements, and tried the save on a profile copy.
- Updated 632 works in the authorized live profile. Added covers to 464
  previously uncovered works and improved covers for 17 works with interior
  pages or blank scans. Added 454 MSRP values, including 302 labeled estimates.
  The remaining gaps are 23 works without covers and 357 editions without MSRP.
  These counts describe this enrichment run and can change with later edits.
- Verified all personal fields, edition identities, ownership, purchase and
  sale records, and previously entered MSRP against the pre-update snapshot.
  The ignored local audit retains item-level sources and the unresolved list.
- All 149 checks passed. Verified batch search, backup/save, the downloaded
  cover after manual refresh, and the saved MSRP source in a synthetic TEST
  PROFILE. The Release build and regular Windows publish succeeded.

## Store suggestions, gifts, and library loans

- Purchased from is an editable dropdown of previously saved vendor names
  across edition purchases and physical-copy history. Typing suggests matching
  names and new store names remain supported.
- Acquisition details include gift and library-loan checkboxes for existing
  entries and individual physical copies. Gifts contribute to owned retail
  value and are excluded from spending and purchase breakdowns. Library loans
  are excluded from ownership and financial totals and retain reading history.
- All 151 checks passed. In an isolated TEST PROFILE, verified that typing
  “am” suggests Amazon, choosing it saves the full name, and gift and library
  states persist. Verified that a library loan clears physical ownership and
  cannot simultaneously be marked gifted or sold.
- The Release build and regular Windows publish succeeded.

## Bulk gift and library marking

- The My Books bulk toolbar includes Keep gift/library, Gift, and Library.
  Apply to selected combines acquisition changes with optional status and shelf
  changes in the existing batch save.
- Changes target each selected book's selected edition and latest unsold copy.
  Existing edition-level purchases use the same gift and library flags as the
  configuration window. If all copies are sold, Library adds a loan record.
- Regression checks cover gift spending, library ownership, selected editions,
  preservation of reading and purchase history, and previously sold copies.
- All 154 checks passed. In an isolated TEST PROFILE, applied Gift and then
  Library to three selected books and verified that both batch updates persisted.
  The Release build and regular Windows publish succeeded.

## Library display and bulk configuration

- Owned and unread requires To read status and a currently held physical copy.
  Ebook-only, audiobook-only, unclassified, sold, and library-loan entries are
  excluded from this section. Digital To read books remain eligible for Top picks.
- My Books Display saves a requested 1–20 cover columns and independent title
  and detail font sizes. Narrow windows reduce the column count to fit.
- Bulk selection supports Shift ranges in either direction using the current
  filtered sort order. The shelf field suggests saved names and accepts new ones.
- Configure selected opens an opt-in batch editor for language, publisher,
  author, work/edition years, pages, rating, status, and additive shelves.
  Only checked fields change; edition edits target the selected edition.
- All 162 checks passed. Synthetic Windows verification covered four-column
  layout, shelf completion, range selection, and a three-book language update
  with preserved selection. Saved records confirmed that unselected books were
  unchanged.
- The Release build completed with no warnings or errors, and the regular
  Windows launcher build was published successfully.

## Home sidebar and annual title plans

- Home now shows the ten most recently saved books across reading statuses,
  newest first, excluding out-of-scope books. Reading updates, metadata edits,
  imports, batch saves, and annual plan changes can move a book into this list.
- Read next has been removed from Home and the book editor. Legacy saved queue
  fields remain readable for compatibility. The numeric reading challenge and
  target editor have moved from Home/Settings to the new top-navigation Goals page.
  Existing annual targets are preserved.
- Goals offers a separate Reads for [year] list. Search My Books by title or
  author to add a title; add missing books through + Add a book first. Show year
  switches lists. Each title occurs once per year and may belong to multiple
  years. Open a title to update its reading; Remove from year preserves the book
  and all reading history. Plans save immediately and merge with duplicate books.
- Completion is derived from an eligible completed reading in the selected year,
  including year-only dates and rereads. A title counts once in its list, while
  the separate numeric challenge still counts each completed reading. Undated
  history and special collections do not satisfy annual completion.
- All 171 synthetic checks passed, covering plan persistence, duplicate adds,
  year removal, history preservation, completion attribution, merging, and recent
  ordering across statuses. The Release build passed with no warnings or errors;
  the regular self-contained Windows publish succeeded after closing the test app.
  The isolated TEST PROFILE verified Home's revised sidebar, adding a planned
  title, switching to a separate year's empty list, and persistence after relaunch
  in the published build. No personal data was used.
- Plans use existing library titles and alphabetical order; manual ordering and
  free-text titles outside My Books are not included.

## Bibliography photo import and combined local citations

- Bibliographies offers Import bibliography photos directly. Choose a source
  book and images, scan offline, correct the draft, review citations/local matches,
  then save. Cancellation preserves successfully scanned pages in the draft;
  individual page failures are reported. Saved originals and Markdown revisions
  use the existing backup and external-edit protections.
- Cited books in My Books combines local matches across EPUB, online, and saved
  pasted/scanned text, without a rating, ownership, or reading-status requirement.
  Titles are deduplicated and retain original citation evidence and source links.
  Individual and combined bibliography views share matching rules. Wrapped OCR
  lines and lost italics can match known library titles with author evidence.
- Synthetic checks verify source deduplication, author mismatches, and combined
  persisted text/EPUB evidence. In an isolated TEST PROFILE, scanned a fictional
  page, reviewed two local matches, and saved the text and retained original PNG.
  Verified the combined view showed one existing title with two citing sources.
- Matches remain suggestions. Unsupported citation styles, OCR spelling errors,
  columns, and missing author/title evidence can prevent matching. Complete text
  is still saved. Other image formats depend on installed Windows codecs; OCR
  requires an installed Windows OCR language. See [BIBLIOGRAPHIES.md](BIBLIOGRAPHIES.md).

## Faster My Books and overlapping to-read groups

- My Books opens at To read in a compact, virtualized text Table without cover
  decoding. Status filters are on the far left; independent shelf and group
  menus narrow the range. Changing status keeps the shelf/group choice. Optional
  title/author/ISBN search is under Find a specific book and waits briefly after
  typing. Covers remains available.
- Normal database browsing materializes at most 50 matching books, after filtering
  and sorting the full library. Show all books expands the filtered range and Show
  first 50 collapses it. Status/shelf/group/search changes reset the limit. My Books
  no longer reloads and retains all book aggregates on navigation. Other screens
  still load their full calculation inputs, and Missing local cover checks files.
- Table rows open with a double-click or Enter. Title/Author headers and sort
  controls stay synchronized. Bulk selection uses Ctrl/Shift and Select all shown
  targets only the loaded rows. Existing batch status, shelf, acquisition,
  configuration, enrichment, and removal workflows remain accessible.
- Book & editions saves overlapping To-read groups with existing-name suggestions.
  Bulk Add to group preserves existing memberships. Groups are independent of
  shelves and persist through status changes, imports, and merges; edit a book's
  group field to remove its memberships. See [LIBRARY-BROWSING.md](LIBRARY-BROWSING.md).
- All 182 synthetic checks passed. On this machine, first-50 database queries
  against a 2,000-book fixture took about 19–22 ms; these are query timings, not
  application-startup or full UI benchmarks. Windows verification in the isolated
  TEST PROFILE confirmed the default 50 rows, shelf/status switching, group
  intersections, 499-row expansion, and a saved custom group on 50 selected books.
  Verified synchronized header sorting, the saved 50-book custom group, editor
  closure with filters retained, and reopened OCR text in the published build.
  The Release build passed without warnings/errors, and the regular Windows
  launcher build was published. No personal data was used.

## Per-book saved change history

- Schema 2 adds an indexed SQLite journal of book creation, updates, and removals
  with before/after snapshots. Database triggers include specialized SQL ratings
  updates as well as normal/batch saves and imports. Merges retain both histories
  under the surviving book. The journal is separate from paged library records.
- Change history at the bottom of the book editor shows dated events and field
  differences, loading 100 entries at a time. Bibliography text/structured-source
  edits and new retained images have their own detail and update the source book's
  timestamp. Unchanged saves preserve timestamps and create no artificial events.
- Existing profiles get a verified pre-history-migration backup and a Tracking
  started snapshot. Schema 1 backups remain restorable and are upgraded before
  further writes. Backups include the journal; restore returns to that timeline.
- Synthetic checks cover starts/progress/finishes/rereads, field details, no-op
  saves, failed batches, attachment edits, merge history, paging, backup/restore,
  and migration of old profiles. History before this upgrade and external file
  edits cannot be reconstructed. See [CHANGE-HISTORY.md](CHANGE-HISTORY.md).
- The Release build passed with no warnings/errors. An isolated TEST PROFILE
  displayed saved note/status/reading changes, including both completed readings
  and their reread transitions, with before/after values in the history viewer.

## Goodreads To-read order and library-addition dates

- Books have optional To-read position and Date added fields, editable in Book &
  editions and visible in the table. My Books defaults to numeric rank ascending
  from 1; Descending reverses it. Unknown ranks remain last. Date/Title/Author
  sorting remains available and applies before the 50-result limit.
- Goodreads reads the canonical to-read shelf's position from Bookshelves with
  positions and its Date Added value. Source-managed values refresh while local
  edits, including explicit blanks, survive imports and merges. Dates remain
  independent of status changes and last-edit timestamps. New local books get
  today's addition date; older undated records are not assigned invented dates.
- Settings offers a targeted preview/recovery from retained Goodreads fields. It
  verifies a backup, updates only rank/date/change time in SQLite, records the
  changes in book history, rejects stale previews, and is idempotent. Other shelf
  positions, invalid dates, and unlinked books remain unknown.
- All 204 synthetic checks passed, including numeric reversal, missing values,
  sorting before pagination, exact field preservation, stale/repeat recovery,
  source refresh, and local overrides through merges. The Release build passed
  without warnings/errors and the regular Windows launcher build was published.
  An isolated TEST PROFILE verified positions 1 upward and reversed from 65,
  displayed dates, editable fields, and the before/after history viewer.
- The authorized normal-profile recovery filled 112 canonical To-read positions
  and 482 Date Added values across 482 books. All 759 book identities and every
  unrelated saved field were preserved exactly; existing profile files were
  hash-checked as unchanged. Verified migration and recovery backups were created.
  The journal contains 759 starting snapshots and 482 recovery events. An independent
  read-back against those snapshots verified the changes; a repeat preview is empty.
- The remaining 117 To-read positions are unknown: 110 books have no Goodreads
  link and seven use the separate Japanese To-read shelf without a canonical
  to-read position. Their source fields are retained and no global ranks were
  fabricated. These counts describe this recovery and can change with later edits.

## Reusable EPUB bibliography import

- Bibliographies and the book editor offer **Import bibliography from EPUB…**
  for any saved source book, independent of Calibre. A linked Calibre EPUB is
  prefilled when available. Local analysis produces a read-only text preview and
  a citation/local-match review; saving is explicit and runs off the UI thread.
- Saving verifies a profile backup, retains the original EPUB by hash, preserves
  personal Markdown and online bibliography records, and records citation evidence
  in source-book Change history. Replacements reject stale file/content previews.
  Recognition now includes **Bibliography of Works Cited** headings.
- All 213 synthetic checks passed, covering unlinked files, analysis without
  saving, backup/source preservation, history, replacement, stale previews, missing
  source books, and unsuccessful extraction. Release build passed with no warnings
  or errors; the regular Windows launcher was published. An isolated TEST PROFILE
  verified the top-level action, preview,
  possible local matches, explicit save, and refreshed bibliography card.
- The authorized God’s Philosophers import saved 337 entries with zero unreadable
  documents. Every citation paragraph was checked against the EPUB in order. Two
  entries lack a recognized title but retain their complete citation text. A verified
  backup and exact source copy were retained; all 759 book identities, unrelated
  fields, personal Markdown, and online bibliography were verified unchanged.
- Dedicated bibliography extraction remains layout-dependent. General endnotes,
  encrypted content, manual section selection, editable structured citations,
  and accepted citation edges remain outside this workflow. Practical steps and
  limitations are in [BIBLIOGRAPHIES.md](BIBLIOGRAPHIES.md).

## Photo bibliography and mixed-note import

- Added manual four-corner page/text selection before scanning, left/right/whole
  presets, a straightened preview, per-photo acceptance/skipping, and additional
  areas from the same photo. Orientation-corrected grayscale areas are projected
  to rectangles with optional local illumination normalization; no additional
  models or OCR downloads are required. The original photo remains unchanged.
- Windows OCR now returns word positions/language and preserves both whole-page
  and overlapping-band recognition for tall areas. Reconstruct wrapped paragraphs
  and numbered notes, flag possible missing note numbers/slant, and label each
  photo/area. Saving retains the original, prepared PNG, crop and raw OCR JSON
  alongside existing Markdown revisions and attachment audit history.
- Review recognizes multiple full publication references in one note and keeps
  full-note review entries, including unresolved short forms and commentary.
  Possible known-title matches can tolerate lost spaces with author evidence;
  identities and absent content are never accepted or filled in automatically.
- Local evaluation used IMG_2792, IMG_2815 and IMG_2829 from the supplied photo
  set. Selected areas removed acknowledgments/facing-page/underlying-page text;
  mixed notes were reconstructed as readable paragraphs. Remaining spelling,
  spacing and note-number errors are visible, particularly on the curved page.
  This is a three-photo evaluation, not an accuracy claim for the entire set.
- An isolated TEST PROFILE verified corner dragging, straightened preview,
  acceptance, offline recognition, reference/full-note review, local matches and
  explicit saving. Evidence-file verification exposed a serialization bug, fixed
  with a named evidence record and a production-settings round-trip check.
  A second UI scan verified the saved JSON contains its source, crop coordinates,
  language, six recognized lines and 27 words. All 228 executable checks passed;
  the Release build passed without warnings/errors and the Windows launcher was
  published. No normal-profile bibliography was overwritten during evaluation.
- Manual selection/review is required. Full curved-page dewarping, automatic
  cross-photo note joining, universal short-reference resolution and accepted
  citation relationships remain limitations. See [BIBLIOGRAPHIES.md](BIBLIOGRAPHIES.md)
  for the workflow and how to use smaller areas for difficult pages.

## Bibliography connections and repeated-work statistics

- Bibliographies offers **Connections & citation stats**, a local snapshot of
  saved EPUB, online and pasted/scanned citations. Work nodes include sources,
  inferred library matches and external cited works. Ambiguous library matches
  remain separate; missing-author external records stay source-specific. Exact
  duplicate citation text within a source–target pair is counted once.
- Native WPF graph shows directed arrows, title search, 1–5-step neighborhoods,
  expansion of several branches together, shortest connection paths, zoom/fit,
  and evidence/source-reader navigation. Arrows retain their citation direction
  even when a path is traversed backwards. Initial views cap at 120 nodes and
  expanded views at 160, with omission messages. Paths use the entire shared
  network; statistics use the full corpus. Retained cross edges are drawn among
  visible works.
- Repeatedly cited works lists distinct citing books and evidence passages with
  sortable columns, title/author filtering, an option for repeated evidence from
  one source, and navigation back into the graph. No ratings or ownership filter
  applies; excluded records remain out of scope. Graph exploration does not save
  book changes or accepted citation identities.
- All 239 executable checks passed, covering chains, parallel branches, cycles,
  self references, external work grouping, duplicates, distinct-source counts,
  ambiguity, missing-author/text-only entries, display limits, empty paths and
  read-only persisted snapshots. Release build passed with no warnings/errors.
  The regular Windows launcher was published after the graph-fitting refinement.
- An isolated TEST PROFILE verified expansion without removing branches, a
  two-step highlighted chain, repeated-work rows including an external work,
  navigation from statistics into the graph, evidence detail and opening the
  correct source citation. A read-only normal-data evaluation built 35 sources,
  5,508 work nodes and 5,491 connections in about 0.4 seconds, with 15 works cited
  by multiple books. These are snapshot counts, not general accuracy benchmarks.
- Identity grouping remains conservative and inference-based. Title/name/OCR
  variants can split counts; parts such as Inferno and Paradiso remain distinct
  from a parent work. Accepted identities, alias/part grouping, graph export and
  external citation discovery remain later work. See [BIBLIOGRAPHIES.md](BIBLIOGRAPHIES.md).

## Shared graph selection correction

- Clicking a shared work in the left list immediately focuses, redraws and fits
  the graph and updates details. Steps changes also update immediately; the
  initial neighborhood is two steps. Graph-node selection retains expanded
  branches. An explicit **Trace from current focus** option preserves path tracing
  when choosing another shared work in the left list.
- Visualization now projects the full citation graph onto multiply cited works
  and their upstream source books. One-source leaves and isolated single-source
  components are excluded, while singly cited source books can bridge deep
  chains. Search lists shared works only. Full-corpus statistics still support
  repeated evidence within one source; those rows cannot open a graph.
- Synthetic checks cover leaf removal, parallel branches, preservation of deep
  bridges, repeated evidence from only one source, and cycle-safe projection.
  All 242 checks passed and Release build passed without warnings/errors. An
  isolated TEST PROFILE verified one-click focus/redraw, shared-only search,
  explicit trace selection, and disabled graph exploration for a single-source
  statistics row. Arrow routing was visually verified to curve around an
  intervening node card, avoiding the appearance of a false connection.
  The regular Windows launcher was published with these corrections.
  Existing identity and evidence limitations continue to apply.

### Whole-library search restored (November 25, 2026)

- My Books has an always-visible title/author/ISBN search with Entire library as
  its default scope. Nonempty global searches bypass status, shelf, group, and
  missing-cover filters; excluded records still follow their explicit checkbox.
  Current filters retains the selected range. Blank search resumes normal
  filtering. Queries search before the first-50 limit and never require Show all.
- Synthetic coverage checks a match outside the selected status/shelf/group and
  beyond the initial 50. An isolated TEST PROFILE UI check found title 1800 in a
  2,000-book fixture through its author while To read remained selected; Current
  filters correctly returned no match. The complete 255-check suite and Release
  build passed. See [library browsing](LIBRARY-BROWSING.md) for usage.

### Citation attribution, dates, and graph membership (November 25, 2026)

- Graph labels state source bibliography → listed work and separate incoming and
  outgoing links. Green/blue/amber node colors and badges distinguish library
  membership and unresolved matches independently of ownership.
- Added per-evidence attribution review from graph evidence and saved structured
  readers: original text, editorial/introduction/translator material, further
  reading, or unreviewed; optional contributor, source edition year, cited original
  year, and cited edition year. Chronology warnings qualify unknown originals and
  later printed years rather than deleting references. Section inference remains
  a suggestion. The original-text-only scope requires a manual original-text
  review and no detected date warning, applying to graph and statistics.
- Separate revision-bound metadata uses optimistic stale-review checks, atomic
  replacement with audit rollback, book timestamps/history, and profile backup
  coverage. Changed sources do not inherit old reviews. No personal bibliography
  was rewritten. Evidence deduplication preserves distinct attribution contexts
  while counting a citing source once. See the
  [bibliography guide](BIBLIOGRAPHIES.md#review-attribution-and-publication-dates).
- All 255 checks passed, covering chronology, editorial context, persistence and
  history, stale reviews/source revisions, backup/restore, scope filtering, and
  evidence deduplication. Release build passed without warnings/errors and the
  local Windows package was rebuilt. An isolated TEST PROFILE UI verified blue
  external/green library nodes, explicit direction, a 1999-vs-1790 warning, saving
  a 2005 editorial review, and clearing the original-only graph. A contradictory
  unreviewed label found during verification was fixed before the final build.
- Attribution remains manual and identities remain inferred. No conflict with
  known dates does not establish correctness when dates are absent. Automatic
  auditing, external bibliography discovery, and accepted identity reconciliation
  remain future work.

### Automatic bibliography photo batches (November 25, 2026)

- Selecting photos now starts the whole batch immediately, without per-photo
  corner selection or Accept page steps. Preview OCR compares four reading
  orientations after EXIF correction. Line-envelope grouping detects substantial
  text columns/pages, excludes narrow facing-page fragments, estimates drifting
  text boundaries with margin, and scans each straightened area at full resolution.
  Two substantial pages scan separately in left-to-right order; uncertain layouts
  fall back to whole-photo recognition with a notice rather than stopping the batch.
- The optional Adjust photo areas action retains the manual four-corner workflow
  for retries. Both paths remain cancellable, append successes to the draft,
  preserve failures by filename/area in the status, and require one final save.
  The automatic path retains source filename/hash, selected rotation, detected
  areas and preview geometry alongside original images, prepared areas, final raw
  OCR words, and warnings. Existing saved evidence remains readable.
- All 259 executable checks passed, including page/fragment separation, two-page
  ordering, perspective drift/margins, uncertain-layout fallback, and new evidence
  field round trips. Release build passed without warnings/errors. Read-only
  sample evaluation covered IMG_2792, IMG_2793, IMG_2794, IMG_2815 and IMG_2829 in
  the supplied photo folder. All produced a main text area automatically, with
  facing-page scraps excluded where detected. A sideways copy of IMG_2792 was
  recovered with the opposite quarter-turn. Diagnostic images/text stayed in
  ignored .local/. This is a sample evaluation, not a transcription accuracy score.
- An isolated TEST PROFILE verified selecting two photos → automatic batch OCR →
  combined draft → Save bibliography, without a range-selection screen. Original,
  area, layout JSON and OCR JSON evidence were retained in that test profile.
  README, design and bibliography usage guide now describe the automatic default
  and optional correction workflow.
  The local Windows package was successfully rebuilt after the running app was
  closed to release its locked files.
- Detection remains heuristic and recognition uses installed Windows OCR
  languages. Blur, severe curvature, sparse or unusual layouts can need optional
  manual correction. Hidden text cannot be restored. Automatic orientation adds
  processing time per photo; no downloaded model, cloud service or new dependency
  was introduced. Existing saved personal bibliographies were not reprocessed.

### Citation interpretation and canonical work review (November 25, 2026)

- Added a Core interpretation layer between raw source evidence and My Books
  matching. Supported mixed notes split into individual full publication references;
  translation/discussion cues no longer become authors or composite titles. Printed
  note numbers, individual reference wording, locators, volumes, edition years and
  translation contributors remain separate from the full preserved note.
- Short author/title references resolve against a unique earlier full reference
  within the same section. Ibid requires one identified reference in the immediately
  preceding numbered note. Missing numbers, ambiguous notes/editions, chapter
  changes and numbering resets leave references unresolved. Repeated editions do
  not supply an arbitrary edition year. Unsupported blocks remain in a review queue.
- Deterministic work keys are independent of My Books, tolerate spacing/case/
  punctuation and normal/inverted contributor order, and keep different full
  contributor names separate. Work identity review corrects canonical fields,
  explicitly merges aliases across bibliographies, or excludes false interpretations
  without rewriting evidence or adding library books. Reviewed IDs survive display
  corrections; unresolved passage decisions use source-revision evidence fingerprints.
- Shared profile identity metadata uses optimistic conflicts and source checks,
  atomic file replacement with audit rollback, source-book history/timestamps and
  backup/restore coverage. Exact legacy attribution reviews and older citation
  recommendation preference keys remain usable when evidence still matches.
- Graphs, cited-library lists and citation recommendations consume processed
  evidence and exclude unresolved interpretations. Distinct citing-book counts
  remain distinct from evidence passages. Parsed reference/note contexts preserve
  multiple occurrences without counting whole-note rows as extra work citations.
- Added Bibliographies → Review processed citations, interpretation status/reasons,
  note/locator/edition details, unresolved filtering and optional complete-note rows.
  Review work identity can use a possible library record's title/author, merge into
  an existing reviewed identity, or exclude an interpretation. Reader/graph views
  refresh after a review; other open snapshots refresh when reopened.
- Synthetic checks cover mixed references, inverted names, contributor/volume/
  locator fields, ambiguous short titles and Ibid, missing notes, chapter resets,
  multiple editions, spacing variants, aliases/merges, excluded interpretations,
  stale source/review rejection, legacy compatibility and backup restoration.
  All 279 checks passed; Release build passed without warnings/errors and the
  local Windows package was rebuilt. An isolated TEST PROFILE verified the source
  picker, interpretation details, unresolved queue, choosing an existing reviewed
  identity and saving, with the unresolved count immediately decreasing. UI review
  also led to clearer reviewed/inferred wording and optional full-note rows.
- Read-only evaluation of the user's example, with and without simulated library
  records, independently identified Klauck, Schneemelcher, Meyer and Ehrman,
  resolved the explicit Schneemelcher short title, and retained uncertain short
  references/missing-note Ibid cases without graph edges. Personal source documents
  were not rewritten. Diagnostics/test profiles stayed in ignored .local/.
- Added [CITATION-PROCESSING.md](CITATION-PROCESSING.md) and updated README,
  bibliography, design and history guides. This remains a conservative pattern
  interpreter, not a universal style parser. Generic spelling repair, manuscript/
  biblical passage identities, comprehensive author-date support, automatic
  cross-source short-form resolution, and one-click unmerge remain follow-ups.

### Combined EPUB bibliography headings (November 25, 2026)

- Fixed recognition of combined Bibliography and Recommended/Suggested/Further
  Reading headings, including embedded line breaks. Existing structural checks
  still exclude table-of-contents links and navigation. Publication/reprint years
  immediately before italicized titles no longer contaminate the author field.
- Failure wording now states that automatic extraction failed rather than implying
  the book has no bibliography. Re-analysis and explicit preview/save remain the
  update workflow; no saved personal source was automatically replaced.
- Read-only inspection of Bearing False Witness found its dedicated section under
  Bibliography and Recommended Reading in text/part0018.html. The fixed reader
  extracted 421 entries with zero unreadable documents from that EPUB. Synthetic
  regression checks cover the combined line-break heading, navigation exclusion,
  publication/reprint author cleanup and intact evidence. All 289 checks passed
  and the Release build passed without warnings/errors.
- README, design and [bibliography usage](BIBLIOGRAPHIES.md) explain re-analysis
  and extraction limitations. Other unsupported publisher layouts remain possible.

### Citation-based Discovery tab (November 25, 2026)

- Added Discovery to top navigation. Shared reading leads finds work targets
  listed by at least two distinct saved source books, including unrated sources.
  Ranking prioritizes the count of finished four/five-star sources, then total
  citing-source count. Repeated notes from one source cannot manufacture a bridge.
- Optional source selection requires every selected source. Title/author search
  and filters apply before a first-50 table limit, with Show all leads available.
  Default reading leads omit completed/other-status local targets; an exploration
  toggle includes them while preserving dismissals, snoozes and exclusions.
- Selected leads show library membership, source evidence/attribution labels,
  why they appear, My Books/find-add actions and shared recommendation preferences.
  Explore shared connections opens the graph focused on that work and carries
  the attribution scope. Original-only scope is available for both Discovery views.
- Moved Cited by books you enjoyed from Recommendations into Discovery's second
  view, retaining its existing finished/high-rated-source and preference behavior.
  Recommendations retains To read and owned-unread sections. Shared-lead ranking
  and preference snapshots load in the background; filtering uses cached ranked
  arrays and one citation-settings namespace query. Refresh reloads library state,
  citations and preferences. No books are added merely by viewing Discovery.
- All 289 checks passed, including unrated sources, enjoyed-source ranking,
  distinct counts, all-selected-source intersections, unresolved interpretations,
  library matches, status/dismissal/snooze/exclusion handling and preference scope.
  Release build passed without warnings/errors and the local Windows package
  was rebuilt with both Discovery and the EPUB detection fix.
- An isolated TEST PROFILE verified navigation, shared leads and membership,
  selecting two required sources, graph opening at the selected work, the moved
  enjoyed-books suggestions, and their absence from Recommendations. Read-only
  evaluation of saved personal evidence found Paul and the Faithfulness of God
  shared by Dominion and The Case for Jesus, outside My Books, as requested.
  No personal bibliographies or reading records were rewritten for the evaluation.
- Added [DISCOVERY.md](DISCOVERY.md) with practical steps, ranking and preferences;
  updated README, design and bibliography links. Discovery depends on saved,
  identified evidence and can miss unresolved/OCR/name variants until reviewed.
  It does not fetch missing bibliographies or treat indirect paths as direct
  citations. General catalog discovery and broader recommendation modeling remain
  future work; no large-library performance benchmark is claimed.

### Full saved-library EPUB rerun (November 26, 2026)

- Reran the current EPUB bibliography reader across all 759 library records:
  207 available unique EPUBs, including retained manual imports, were scanned;
  552 records had no available linked EPUB. This was an explicitly authorized
  Scrinium operation, not an automatic import or a change to app behavior.
- Created and verified a complete pre-rerun profile backup before saving. Applied
  two newly recovered bibliographies (919 entries combined) and 16 updates to
  existing bibliographies (40 additional entries plus extraction metadata changes).
  All 18 saves passed verification and recorded bibliography change history.
  The profile now contains 37 saved EPUB bibliographies and 9,698 entries.
  These are citation entries, not a count of distinct or verified works.
- Replacement required the same source EPUB hash and preservation of every old
  citation's text, archive member and anchor. Four previously saved special-layout
  extractions were not reproduced; another returned only two entries instead of
  105 because its bibliography is image-based. All five were left intact. All 19
  untouched saved EPUB bibliography files passed byte-for-byte hash checks.
  Remaining unsupported formats include leaf blockquotes, split-document lists,
  additional reading/resource headings and image-only bibliographies. One scanned
  EPUB reported two unreadable content documents; extraction is not comprehensive.
- Verified that all book fields except the intended update timestamps remained
  unchanged and that 167 existing non-EPUB evidence/source/review files remained
  byte-for-byte unchanged. Rebuilt graph evaluation found 36 works cited by more
  than one source and 34 Discovery leads; these remain inferred from saved evidence.
- Private per-book scan/apply reports and verification results remain in ignored
  `.local/epub-rerun/`; source copies and the verified backup remain in the personal
  profile. None are included in Git. Open Bibliographies to inspect the saved
  results, or refresh Discovery if it was already open during the rerun. The
  normal per-book reanalysis workflow remains documented in
  [BIBLIOGRAPHIES.md](BIBLIOGRAPHIES.md); no batch-scan UI was added.
- Validation: all 289 executable checks passed using isolated synthetic profiles;
  the Release build passed with zero warnings/errors. No application code,
  packaging or launch behavior changed, so no new package was required.

### Read markers in bibliography connections (November 26, 2026)

- Connection nodes now use purple and a Read badge when a local book has Read
  status or any completed reading, including undated history and current rereads.
  Unread local works remain green, external works blue, and ambiguous matches
  amber. Reading markers are independent of ownership and retained through the
  shared-network projection. Closing the graph's book editor reloads the graph.
- All 291 executable checks passed and the Release build passed with zero
  warnings/errors. Synthetic graph checks cover source/target completion,
  rereading, unread/external records and projection. An isolated TEST PROFILE
  visually verified purple completed and rereading nodes beside green unread
  nodes and a blue external node. Updated the bibliography usage guide.

### Shelf-photo book import (November 26, 2026)

- Added Import shelf photos beside Add a book. Multiple photos run through the
  existing offline Windows OCR at all four reading orientations after EXIF
  correction. Editable result tabs retain every orientation, with cancellation,
  completed-result retention and per-file/orientation failures. Original photos
  are unchanged; temporary prepared images are cleaned after the batch.
- Select recognized text into title/author fields, correct it, then use the normal
  local/catalog/optional online lookup and book editor. Existing books can be
  opened without changing their ownership/history; new entries default to Physical.
  Each book requires an explicit save and closing refreshes the library.
- All 291 executable checks and the Release build passed, with zero build
  warnings/errors. An isolated TEST PROFILE verified a synthetic two-title image,
  four result tabs, reviewed title/author transfer into lookup, offline manual
  entry, saving and the new title appearing in the refreshed library. The local
  self-contained Windows package was rebuilt successfully with both changes.
- Added [SHELF-PHOTOS.md](SHELF-PHOTOS.md); updated README and design. This is a
  reviewed OCR-assisted importer: automatic spine segmentation, title/author
  pairing and bulk adding are not implemented. Wide shelves, mixed or decorative
  type, blur and glare can need cropped close-ups or manual correction. Recognition
  quality on real shelf photos has not been measured. Unsaved OCR is session-only;
  photos are not retained in the profile. No personal books were imported for tests.

### Shelf-photo evaluation and one-time inventory import (November 26, 2026)

- Examined five user-supplied real shelf photos. The whole-scene Windows OCR
  pipeline missed most visually readable titles. Sample comparisons in both
  rotation directions, with/without page contrast and with cropping, recovered
  only fragments. No reliable importer improvement is claimed. README and the
  shelf guide now explicitly describe the experimental tool's observed failure.
- Used the user's authorized one-time AI-assisted fallback: visually transcribed
  100 identifiable works, deduplicated overlapping views and reviewed each match
  against the 759-book library. Added 68 new Unclassified works with physical
  ownership, separate unverified physical editions for 28 existing works, and an
  inventory shelf for four already-physical works. All 100 use Shelf photos
  2026-11-26. The saved library now contains 827 books.
- Verified a full pre-import backup before the transactional save. Checked every
  existing book for preservation of personal fields, reading history, old editions
  and selected edition; only the inventory shelf, intended appended physical
  editions and change timestamps differ. Verified all 1,079 existing non-database
  profile evidence/cover files retained their hashes. No original photo changed.
  A source-hash/book-ID audit mapping and repeat-import guard were saved atomically.
- Isolated validation exercised all 100 planned results with separate test-profile
  storage, existing-field preservation, physical ownership, backup validation and
  repeated saving without duplication. All 291 executable regression checks passed.
  No application code, packaging or launch behavior changed, so no build/package
  update was needed. Private manifests, helper programs and per-title results
  remain ignored in `.local/shelf-review/`; no personal inventory entered Git.
- Some author names remain partial or unknown. Exact editions, ISBNs, publication
  dates, covers, prices and reading status were not invented. Unreadable/mostly
  hidden books and a graphic novel outside scope were omitted. Two visible copies
  of one work do not establish verified edition/copy records. This completes the
  one-time import; reliable spine detection/recognition and bulk review still need
  a larger importer redesign. The shelf guide documents how to find and review
  the imported books and complete their metadata.

### Explicit physical copies and default editions (November 26, 2026)

- Audited the 100 shelf-photo inventory IDs directly in the saved database.
  All had an edition-level Physical holding, but none had an explicit physical
  copy record and 28 still defaulted to the older nonphysical edition. The earlier
  ownership check did not verify the book editor's default edition or copy records.
- Following the user's correction request, recorded one explicit owned physical
  copy for each inventory work and selected its physical edition by default.
  Changed 28 default edition IDs. Preserved old ebook editions and all reading
  history edition links. Migrated existing edition-level purchase information
  into its physical copy where applicable, preserving recorded spending/retail
  amounts without duplicating purchases. Unknown purchase details stay unknown.
- Created and verified a complete pre-correction backup. Verified persisted
  results for all 100 IDs, exact preservation of all 727 unrelated books, and
  only the planned copy/purchase migration, default-edition and timestamp changes
  on the inventory books. Reapplying the correction makes no further changes.
  Isolated synthetic checks covered persistence, history/notes preservation,
  legacy purchase migration, unchanged recorded purchase totals, backup validation
  and idempotency. Private audits and reports remain in `.local/shelf-review/`.
- Updated the shelf-photo guide's review steps. No application code or packaging
  changed, so no new build or package was required. Exact photographed editions
  remain unverified; one work with two visible spines still has one recorded copy
  pending edition/copy review.

### Final multilingual shelf-photo inventory (November 26, 2026)

- Visually reviewed ten more user-supplied photos and compared identified works
  with the saved 827-book library. Imported 77 new works and reconciled 58 existing
  works, including one readable lower-shelf title caught in the final review.
  The library now has 904 books. All 135 batch works use Final shelf photos
  2026-11-26 and have an explicit owned physical-copy record and physical default
  edition. Existing editions and reading-history edition links remain intact.
- Retained 22 Japanese titles in original script with Japanese edition language.
  Checked Japanese bibliographic/publisher sources to distinguish prose novels,
  memoirs, criticism, interviews, poetry and cookery references from comics and
  software. Art/photography and music books remain eligible in separate categories.
  New works comprise 42 Unclassified, 23 Reference only, 11 Photography / art and
  one Music book. Existing user classifications and writing were preserved.
- Omitted six identified manga/graphic-novel volumes and four packaged games,
  along with stationery/product packaging. The user explicitly chose Reference
  only for the two queried borderline items: a magazine supplement and a
  screenshot/dialogue film book. Their inclusion is recorded as a batch-specific
  decision. Three poorly identified items/groups remain in a private unresolved
  report, without fabricated titles or library records.
- Verified complete pre-import and pre-supplement backups and used transactional
  saves with source-hash/book-ID audit mappings and repeat-import guards. Checked
  every saved result, physical default/copy, old book/edition/reading fields and
  unaffected records. Known current/lifetime purchase amounts stayed unchanged;
  all 1,079 pre-existing non-database evidence/cover files retained their hashes.
  Original source photo hashes also stayed unchanged. No reading activity or
  purchase details were inferred.
- Isolated synthetic validation covered Unicode/Japanese, special categories,
  scope rejection, approved reference cases, explicit copies, physical default
  editions, legacy purchase migration, field/history preservation, backup,
  persistence and idempotency. All 291 executable regression checks passed.
  No application code, packaging or launch behavior changed; no build/package
  update was required. Private inventory, source citations, matching decisions,
  omitted items, helper programs and verification reports stay ignored in
  `.local/shelf-final/`. Updated the shelf-photo usage guide with review steps.
- Some contributors, exact ISBNs/editions and one field guide's regional volume
  remain unverified. The existing experimental OCR importer was not changed;
  this was an authorized one-time AI-assisted operation.

## Owned unread backlog / Shame stats (November 26, 2026)

- Added four cards at the top of Statistics: owned unread works, remaining
  pages, recorded spending in CAD (with separate MSRP), and estimated reading
  hours. Scope switches between all owned formats and physical copies only;
  sold copies, loans, completed works/rereads, reference/music/art collections
  and excluded records do not contribute. Works count once, while money counts
  held copies/editions. Gifts contribute no spending.
- Remaining pages subtract latest recorded current/partial/DNF progress using
  the reading edition's fraction. Owned-edition fallbacks, missing pages,
  unconvertible progress, missing amounts and pending currency conversion have
  explicit coverage counts. Unowned editions never provide fallback page counts.
  All-unknown page/time data remains unknown; an empty backlog is zero.
- Added an immediate 50–600 wpm slider with a 238 wpm default and reset button.
  Speed and ownership scope save per profile. The rough hours calculation
  explicitly assumes 250 words/page; the English reading-rate source and
  language/layout/audiobook limitations are documented in the new usage guide.
  Foreign money uses the existing dated cached Bank of Canada rates; reopening
  Statistics after refreshing rates updates the cards.
- All 311 executable checks passed, including 20 new backlog cases covering
  ownership, multiple copies, scope, categories, progress, edition fallbacks,
  missing metadata, foreign money, speed scaling and saved preferences.
  Release build passed with no warnings/errors; local self-contained Windows
  package rebuilt. Computer-use verification in `.local/shame-ui/` confirmed
  the TEST PROFILE banner, four-book/640-page/CAD33 totals, physical-only
  three-book/540-page/CAD30 totals, live inverse speed scaling and preference
  restoration after leaving/reopening Statistics. No personal records changed.
- Updated README, approved design, and [Shame stats usage](SHAME-STATS.md).
  Actual extracted word counts, language-specific speed defaults, resale
  valuation and a full high-DPI/theme sweep remain outside this change.

## One-time subject shelf cleanup (November 26, 2026)

- Inspected the current 878-book library and reviewed all 372 non-excluded
  Unclassified/To read records against existing subject-shelf examples. Applied
  176 additive memberships across 150 works: 50 Unclassified and 100 To read.
  The other 222 reviewed records received no changes. The user explicitly
  approved two new shelves: politics-and-society (45 books) and education
  (10 books). Existing subject additions: history 34, philosophy 29, biography
  18, parenting 14, christian 13, buddhism 5, grammar-and-linguistics 4, music 3,
  and photography 1. Counts overlap where a book fits several subjects.
- Preserved every existing membership, including exact protected memberships
  for favorites, university, college, partially-read and did-not-finish. Only
  clearly explicit nonfiction philosophy was added; philosophical fiction and
  borderline essays were left alone, per the user's clarification. No new
  general fiction/literature shelf was created. Uncertain identities and books
  without a fitting approved subject remain without a new subject membership.
- Created and validated a complete pre-change backup before transactional saving.
  Required the saved library to match the reviewed snapshot; retained the policy
  and book-ID additions manifest atomically with the batch. Verified every saved
  book: only intended shelf additions and update timestamps changed on targets,
  all other book fields stayed intact, and all 728 unrelated records stayed
  unchanged. All 1,079 existing non-database profile files retained their hashes.
  Reapplying the same additions is idempotent, and a batch marker blocks repeats.
- Isolated synthetic validation passed for persistence, preservation, scope,
  protected/unapproved-shelf rejection, backup validation and idempotency. All
  311 executable regression checks passed. No application code, packaging or
  launch behavior changed, so no new build/package was necessary.
- Updated [library browsing](LIBRARY-BROWSING.md#subject-shelves-and-the-one-time-cleanup)
  with filtering steps and the distinction between subjects and reading status.
  Statuses, To-read groups, order, reading history, ratings, ownership and writing
  were preserved. Private snapshots, rationale, consulted publisher sources,
  per-book additions/unchanged reports and verification remain ignored in
  `.local/shelf-cleanup/`; no personal inventory is committed. This is a one-time
  cleanup, not an automatic classifier or a claim of exhaustive subject tagging.

## One-time Goodreads-priority duplicate cleanup (November 26, 2026)

- Scanned the current 858-book library across all statuses/shelves using saved
  ISBN/work identifiers, normalized and approximate titles, authors, edition
  metadata and manually reviewed aliases. Consolidated 26 duplicate pairs into
  832 records: retained the Goodreads record for 23 pairs and used explicitly
  user-approved survivor/copy decisions for three pairs without Goodreads.
  All 476 Goodreads record IDs and source references remain unchanged.
- Preserved canonical Goodreads titles/authors, statuses, ratings, reviews,
  selected editions, ordering and reading histories. Carried over alternate
  editions, Calibre links, shelf/group memberships, plans and personal writing.
  Fourteen undated markers from duplicates remain as Superseded rather than
  additional completion/partial events; their original outcomes remain in the
  backup and historical before-documents. Three approved physical-copy pairs
  were consolidated to one owned copy each; the active reading and selected
  purchase details were retained. Alternate edition identities remain available.
- Created and validated a full pre-cleanup backup; rejected the initial stale
  preview before saving, then inspected changes and refreshed the snapshot.
  Applied the reviewed merges in one database transaction with an ID mapping
  and repeat guard. Reassigned both records' change events to the survivor;
  copied eight bibliography/source files from four duplicates to the retained
  IDs without altering the originals. No bibliography destination collisions
  occurred. Historical import/shelf audit mappings remain historical, with the
  new consolidation mapping identifying their surviving IDs.
- Verified every saved record against the prepared result. All 806 books outside
  the pairs stayed unchanged; all 1,087 pre-existing evidence/cover files retained
  their hashes, all 1,863 existing history rows retained their contents (apart
  from the intended book-ID reassignment), and all 317 existing settings remained
  unchanged. Database integrity check passed. Synthetic validation covered the
  exact transaction, rollback on repeats, canonical priority, activity, notes,
  shelves/plans, bibliography/history transfer and single-copy purchase handling.
  All 311 executable regression checks passed. No app code or packaging changed;
  no build/package update was needed.
- Retained the user's separate Japanese reading goal, separate volumes,
  different-author titles, and broader collections/omnibuses. The broad final
  scan's 32 remaining candidates were reviewed as distinct works/volumes or
  component-versus-collection cases. Poorly identified records can still hide
  duplicates; this does not claim exhaustive identity resolution. The app's
  ordinary merge workflow was not changed to apply this batch's stronger
  Goodreads/history or physical-copy policies automatically.
- Updated [library browsing](LIBRARY-BROWSING.md#reviewed-duplicate-cleanup) with
  refresh, edition/history inspection and scope notes. Per-pair reports,
  rationale, source evidence, snapshots and verification stay ignored in
  `.local/duplicate-cleanup/`; no personal inventory entered Git.

## Bibliography paste, matching and linked notes repair (November 26, 2026)

- Diagnosed the reported failures using saved evidence, without rewriting the
  personal profile. The existing yearless title–author paste produced no
  connectable references; edition branding prevented a local title match. The
  linked Calibre EPUB was present and readable, but its dedicated Notes section
  was unsupported. These were application pipeline gaps, not evidence of a file
  permission failure. External reader launching failure was not reproduced.
- Added numbered, yearless Title — Author / Title – Author interpretation,
  including compact note prefixes and longer note numbers. Raw source text stays
  intact. Bounded note blocks also prevent OCR/local suggestions from using an
  entire pasted list as evidence. Supported edition branding is normalized in
  both library matching and graph indexing; accents remain normalized, while
  wrong authors, meaningful parenthetical differences and ambiguous records are
  preserved as distinct/uncertain. No per-book identity overrides were used.
- Paste editor now reports identified references, distinct local matches and
  unresolved counts after typing. Save explicitly says it updates connections.
  Saved readers combine pasted/EPUB/online evidence and reload after editing,
  preserving the selected evidence where possible. Graph source-bibliography
  edits reload connections. Added Include single-source references while
  retaining the default shared-network view and separate attribution scope.
- EPUB extraction now handles complete numbered notes in dedicated
  Notes/Endnotes/Footnotes sections, chapter contexts and linked headings. It
  excludes navigation, abbreviation legends and indexes. Structured notes pass
  through the same reference/short-reference/Ibid processing as pasted text.
  Linked EPUB import starts analysis automatically, retaining explicit backed-up
  saving and source-hash/stale-preview protection.
- Added read-only Calibre UUID lookup when a stored file path has moved. EPUB
  opening prefers an installed Calibre ebook viewer; missing-reader errors are
  distinguished from missing files. Original Calibre libraries are not changed.
- Read-only real-example evaluation identified 337 of 338 supplied list entries,
  uniquely matched the reported existing work, and extracted 857 numbered notes
  from the linked EPUB. The already-pasted long notes yielded 532 connectable
  references; unidentified/non-book prose remains preserved. These are inferred
  references, not verified original-author attributions or an exhaustive audit.
- All 324 checks passed, including 13 new end-to-end cases for paste/save/replace
  graph behavior, edition/author/ambiguity safeguards, endnotes context and moved
  Calibre paths with catalog byte preservation. Release build passed. Isolated
  TEST PROFILE UI verification confirmed live 1-reference/1-match feedback,
  saving, the resulting single-source graph edge, automatic linked-EPUB
  analysis and backed-up saving. Local Windows package rebuilt.
- Updated README, bibliography, citation-processing and design documentation. No personal
  bibliography or Calibre source was manually repaired. Private diagnosis and
  isolated fixtures remain ignored in `.local/bibliography-repair/`. Image-only
  notes, arbitrary publisher layouts, unsupported citation styles and genuinely
  ambiguous identities still require review; no background scan of every EPUB
  on startup was introduced.

## Online bibliography discovery investigation (November 26, 2026)

- Audited the online lookup, retrieval, citation and matching paths. Discovery is
  Internet Archive-only, followed by public EPUB/scan-text retrieval; Open Library
  and Google Books metadata are separate. No model client, API-key/model setup or
  general search integration exists in the executable.
- Live read-only title/author searches returned zero Rubicon editions and one
  CCC modifications document, not a verified full edition. Web research verified
  a primary CCC citation on the Vatican site and an indexed USCCB citation-index
  lead. A complete Rubicon bibliography was not verified; publisher/catalog leads
  cannot substitute for reference text.
- Recorded source links, gaps, provider options, evidence/coverage rules and a
  staged implementation proposal in [BIBLIOGRAPHY-DISCOVERY.md](BIBLIOGRAPHY-DISCOVERY.md).
  Updated the user guide with the current online limits. No application behavior,
  personal data, credentials or paid-service configuration changed. Build/check
  scripts were not rerun for this documentation-only investigation; validation
  comprised code inspection, the live existing-lookup harness and source checks.

## Calibre EPUB rescan and additional note layouts (November 26, 2026)

- Re-scanned 220 distinct linked/retained EPUB files using the current extractor,
  resolving moved Calibre paths by UUID. Inspected the full Calibre EPUB catalog
  as well: 229 EPUB records, including 28 without a current app UUID link. Three
  unlinked files yielded automatic extractions but lacked a clear title/author
  match to an existing eligible app book; they were not imported as new books or
  assigned speculatively. Calibre catalogs and source editions were read only.
- Added automatic support for paragraph-styled Notes headings, spaced/bracketed
  numbering, semantic notes and implicit list items. Notes preserve chapter
  context from supported styled paragraphs, omit navigation backlinks and avoid
  duplicate nested paragraphs. Suggested Further Reading and Suggestions for
  Further Reading headings are recognized. Regression fixtures use synthetic data.
- Reviewed remaining failures and imported four source-specific layouts as
  complete raw note/essay blocks with EPUB member provenance; this does not add
  generic essay/div-notes extraction to the app. Combined fresh and prior evidence
  from identical source hashes for three books where replacement would omit
  earlier entries. Preserved the reviewed bibliography whose automatic output
  contained only introductory commentary; another previously imported split
  bibliography remains preserved despite automatic extraction failure.
- Verified a full-profile backup before applying 47 imports: 27 new and 20
  expanded collections, zero failed saves. Saved EPUB evidence grew from 9,698
  to 31,296 blocks across 64 collections, an increase of 21,598. These are raw
  note/reference blocks, not distinct or fully resolved cited books. Graph and
  discovery recomputation succeeded with 120 shared works and 112 reading leads.
- Verified all book metadata except intended update timestamps remained identical,
  and 197 existing non-EPUB evidence/source files plus any global work-identity
  file were preserved by hash. Source copies and bibliography change history were
  checked for every saved import. Private plans, adapters, diagnostics, retained
  samples, reports and backup location remain ignored under
  `.local/calibre-bibliography-rescan/` and `.local/calibre-bibliography-audit/`.
- All 327 executable checks passed, including three new layout/context checks;
  Release build and local Windows publish passed. Updated bibliography usage and
  design documentation. No UI flow changed; UI automation was not repeated.
  Unsupported/malformed/image-only layouts, split sections, and PDF-only editions
  can still require assistance; this is not exhaustive bibliography recovery or
  a new automatic library-wide import feature. Earlier batch reports were found
  during this investigation; the preceding conversational claim that no earlier
  library-wide retry had happened was incorrect.

## Assisted GPT bibliography export, batch 01 (November 26, 2026)

- Matched all 20 supplied source books by library ISBN and normalized title/author.
  Validated sequential reference numbers and declared counts: six partial results,
  14 unavailable results and 434 supplied lines. Treated export instructions as
  source data rather than executable or higher-priority instructions. No missing
  entries, authors or original-source wording were invented.
- Saved six partial online-source bibliographies after a verified full-profile
  backup. Each retains the complete original export by SHA-256, reported source
  URLs, scope/edition limitations, original numbered lines, type annotations and
  normalized title/author fields. Clear editorial role tags are removed only from
  normalized names. These are GPT-supplied transcriptions, not claims of independent
  entry-by-entry verification or reviewed original-author attribution.
- Retained 264 connectable inferred references and 170 non-connectable entries:
  44 explicitly recommended readings, 31 further-reading entries in a mixed book
  result, 90 entries in a combined references/suggested-reading section whose
  individual relationship was not established, and five incomplete/OCR/unknown-
  author entries. Non-connectable interpretations survived save/reopen and stayed
  excluded from automatic connections. Preserved two reported source-edition
  differences in the scope notes. Article/chapter labels remain in section/raw
  evidence; cited works were not imported as owned books.
- Unavailable results remain leads in the retained batch and private report;
  no empty bibliography was created for them. Existing EPUB/pasted/online sources
  were not overwritten. Verified all 832 book records unchanged except intended
  update timestamps, and 303 prior evidence/source files plus any global identity
  file preserved by hash. Source retention, history, saved entry counts and graph
  recomputation passed; the graph reports 125 works cited by multiple sources.
- Changed the bibliography viewer's source action to **Open bibliography source**
  for valid HTTPS sources, removing its incorrect Internet Archive-only labeling
  and opening restriction for imported research. The existing Archive search and
  downloader remain unchanged. All 327 checks, Release build and local Windows
  publish passed; no UI automation was repeated for this small source-link change.
- Updated bibliography usage and design notes. Private preparation/apply reports
  remain ignored under `.local/gpt-bibliography-batch-01/`. This was an assisted
  data import, not a new in-app batch-file parser, automatic web search, coverage
  verification service, or automatic merge of later exports into existing sources.

## Assisted GPT bibliography exports, batches 02–03 (November 26, 2026)

- Reviewed 36 supplied source-book results and matched them to existing records:
  ISBN plus normalized title/author where supplied, unique title/author otherwise.
  Validated numbering and declared totals separately for both exports: 369 and 66
  numbered entries. No book records, owned editions or external catalog data were
  imported. Embedded export instructions were treated as source material to review.
- After a verified full-profile backup, saved 15 online-source bibliographies:
  435 numbered entries plus nine additional unnamed/non-work note blocks. Retained
  both original exports by hash with URLs, raw reference lines, type labels,
  separate page/chapter locators, scope and edition differences. The two results
  reported complete retain their named-section limitations and unverified edition
  correspondence; they are not certified complete bibliographies for owned editions.
- Preserved 310 connectable inferred references, including 116 explicitly
  attributed editorial/introduction/translator references. Those editorial entries
  are not marked reviewed original-author evidence. Preserved 134 non-connectable
  entries: 84 in a mixed consulted/cited source list, 30 selected-reader bibliography
  items, three explicit recommendations, three indirect citations, five uncertain
  identities/author lists, and nine non-work notes. No unnamed source was given an
  invented work identity. The 21 results with no entries remain unavailable leads;
  no empty bibliographies were created.
- Verified save/reopen interpretation counts, retained source hashes, history and
  graph recomputation. All 832 book records stayed identical except intended
  update timestamps; 315 prior bibliography/source/identity files were preserved
  by hash. Existing EPUB, pasted and batch-01 evidence was not overwritten. The
  refreshed graph reports 126 works cited by multiple source books.
- Updated the bibliography guide for locator fields, editorial attribution,
  indirect references, unnamed evidence and section-scoped completeness. Private
  preparation, validation, import results and backup location remain ignored in
  `.local/gpt-bibliography-batches-02-03/`. App code and packaging did not change,
  so build/publish and UI checks were not repeated for this assisted data import.
  Reported reference identities and completeness were not independently verified
  against every underlying publication; ambiguity and coverage limits remain visible.

## New-book To-read order and Home sidebar height (December 2, 2026)

- New eligible To read books saved through the book editor receive the highest
  current non-excluded To read position plus one when the field is blank, starting
  at 1 for an empty numbered list. The assigned position is local and the editor
  updates its field after saving. Explicit numbers, existing unknown values and
  source-managed import behavior remain preserved; other books are not renumbered.
  Assignment and save share the store lock, and exhausting the integer range gives
  a clear error without creating a partial book.
- Home's Recently changed books card now fills its available column height. The
  heading stays fixed above an internal scroll viewer; the ten most recent books
  and their ordering are preserved. Reading cards retain independent scrolling.
- All 333 executable checks passed, including six new checks for first/sequential
  appends, gaps, ignored Read/excluded positions, explicit/existing positions,
  non-To-read additions and overflow rejection. Release build and local Windows
  publish passed. A test-only variable naming conflict in the initial check build
  was corrected before the successful run.
- Isolated TEST PROFILE UI verification added a book with a blank position through
  the normal manual add workflow and confirmed positions 1, 7, 8 in My Books;
  reopening the isolated store after closing the app confirmed position 8/local.
  Visually checked the full-height sidebar at restored and maximized sizes, and
  scrolled its contents while its heading and the reading column stayed in place.
  Synthetic data and build logs remain ignored under `.local/dec02-ui/` and
  `.local/dec02-*.log`; the normal personal profile was not used for verification.
- Updated README, library browsing usage and design documentation. Existing
  unknown ranks are not backfilled automatically; they remain last under the
  established unknown-position sorting rule.

## One-time To-read position backfill (December 4, 2026)

- At the user's request, assigned positions to all 156 non-excluded To read books
  whose saved position was null. Appended 136–291 after the highest current rank
  of 135, ordered by pre-cleanup UpdatedAt from oldest to newest, then title and
  book ID for stable ties. Marked assigned positions local to preserve them on
  future imports. Existing ranks, including any prior gaps or ties, were retained.
- Prepared a read-only snapshot/plan and validated the exact targeted transaction
  against isolated synthetic data: chronological append, excluded/non-To-read
  preservation, existing ranks, field scope, settings/history, idempotency and
  stale-plan rejection. Acquired the profile lock and verified a full-profile
  backup before applying the transaction; the update also checks original record
  contents to reject changes since planning.
- Only ToReadPosition, ToReadPositionIsLocal and UpdatedAt changed on selected
  books. Verified all 839 book records for scope, per-book change history, settings
  preservation, zero remaining eligible unnumbered books and database integrity.
  All 345 existing bibliography/source files were unchanged by hash. A failure
  in transaction validation would roll back the full batch.
- Updated library browsing instructions with refresh/sort steps. Private baseline,
  original modification dates, numbered plan, synthetic validation and backup/
  verification reports remain ignored under `.local/to-read-rank-backfill/`.
  Personal inventory/database/backups are not committed. App behavior and package
  did not change, so build/publish and UI checks were not repeated for this data
  cleanup. Future new-book auto-append remains the existing editor behavior.

## Scrinium transfer verification (December 4, 2026)

- Compared the former `personal-library-analysis` checkout with Scrinium before
  archiving it. All 148 tracked files have the same Git tree; all 36 commits
  referenced by the old repository's refs and reflogs exist in Scrinium. Both
  working trees were clean before this task. Differences in 76 checked-out text
  files were line endings only, not missing content.
- Recovered 27,256 ignored/local files (4,627,068,966 bytes) that the Git checkout
  had not transferred: local tooling/package caches, synthetic profiles, retained
  diagnostics and source material, build output, and launch shortcuts. Verified
  all 27,404 non-Git source files by SHA-256, allowing only the confirmed tracked
  line-ending differences. Local/personal material remains ignored; no Goodreads
  or Calibre import or normal-profile update was performed.
- Moved the complete original checkout to
  `D:\Drake\git-projects\.old\personal-library-analysis`, retaining its local Git
  refs, reflogs and objects. Verified all 28,542 archived files (4,632,861,870 bytes)
  against their original SHA-256 hashes and all 12,628 directories against the
  inventory. Archived Git integrity passed and the former path is absent. Windows
  interrupted the initial directory move; verified the partial locations against
  the inventory before safely completing the move with no failed files.
- Regenerated the then-current normal/demo shortcuts for the Scrinium repository
  path and verified their launch arguments and working directories. This transfer
  initially retained the legacy application name and profile location; the later
  full rebrand supersedes those shortcut and product names.
- All 333 synthetic executable checks, the Release build (zero warnings/errors),
  and the self-contained Windows publish passed from Scrinium. The initial
  restricted-network run could not retrieve NuGet vulnerability data; the retry
  with network access passed. No UI behavior changed or UI automation was repeated.
- Updated README folder/launch guidance and the design's repository name. Private
  inventories, SHA-256 manifests, copy reports and validation logs remain ignored
  under `.local/transfer-verification/`.

## Full Scrinium rebrand (December 4, 2026)

- Renamed the application, window titles, dialogs, synthetic cover labels,
  solution, projects, namespaces, assemblies, OCR resources/environment names,
  HTTP user agents, published package and normal/demo shortcuts to Scrinium.
  Updated documentation and source links throughout. The published executable is
  `artifacts/Scrinium/Scrinium.exe`; use **Scrinium** or **Scrinium - Demo** in the
  repository root. Shortcut generation removes only legacy generated links owned
  by this checkout.
- New profiles default to `%LOCALAPPDATA%/Scrinium`. Existing databases under
  `%LOCALAPPDATA%/PersonalLibrary` continue opening in place when no Scrinium
  database exists; neither profile is moved, merged, imported, or overwritten.
  Settings shows the active location. `SCRINIUM_DATA_DIR` and `SCRINIUM_DOTNET`
  are the current overrides; legacy names remain accepted for saved commands.
  Normal launch clears both profile overrides. Database and backup formats remain
  unchanged, preserving old backups and evidence.
- All 339 checks passed, including six synthetic checks for new/default paths,
  legacy file-byte preservation, reopening saved books/history/settings/evidence,
  override precedence, empty-folder fallback and separate existing profiles.
  Release build passed with zero warnings/errors and Windows publish passed.
  NuGet vulnerability lookup required a retry with network access.
- Isolated Windows verification confirmed the **Scrinium — TEST PROFILE** title,
  visible test banner, Scrinium header and synthetic cover labels, and Settings'
  isolated `.local/rebrand/ui/profile` path. No normal-profile data was opened.
  Private logs and synthetic fixtures remain ignored under `.local/rebrand/`.

## Consecutive To-read order after removal (December 4, 2026)

- Removing an eligible To-read book now renumbers the entire remaining numbered
  To-read list from 1, preserving position/title/ID order. This also covers status
  changes, starting a reading, exclusions, bulk saves and duplicate merges. Only
  actually removed records count after a partial Calibre removal. Renumbering and
  the initiating save/deletion commit in the same transaction with change history;
  a failed rank write rolls back the related database changes.
- Unknown positions stay unknown; other statuses and excluded records retain
  their saved values. Shifted ranks become local choices protected from later
  Goodreads refreshes. Earlier unaffected books receive no unnecessary writes or
  change events. Browsing filters, result limits and direction do not restrict
  renumbering.
- Added **My Books → Renumber To-read order** beside the sort controls to repair
  gaps and ties from earlier removals. It verifies a full profile backup before
  saving, refreshes the table and reports the changed count. Repeating it on a
  consecutive list is a no-op. Editor and merge dialogs now refresh the cached
  library view on close while retaining search, filters, selection and scroll.
- All 355 executable checks passed, including 16 new regression checks covering
  first/middle/last and bulk removals beyond 50 books, field/evidence/history
  preservation (including raw stored metadata), status/exclusion changes, stale
  previews, idempotent backed-up repair, transactional rollback on a forced
  failure, merges and source refreshes.
  Release build passed with zero warnings/errors; Windows publish passed. Fixed
  the new button's initial C# closure initialization error before the successful
  build. The NuGet vulnerability lookup required network access.
- In an isolated TEST PROFILE, verified repairing fictional positions 2, 4, 7
  to 1, 2, 3 with a blank retained and a successful backup notice. Started reading
  the first book through the editor and confirmed the cached To-read table
  immediately showed remaining positions 1, 2, blank on close. A preliminary UI
  run exposed the stale-table behavior and prompted the refresh fix. Reopened the
  final saved store to verify reading state, notes, queue positions and a valid
  pre-repair backup. No normal profile or personal source data was used.
- Updated README, the browsing guide and design. Synthetic fixtures, retained
  prior package and logs remain ignored under `.local/rebrand/`. Existing gaps
  can be repaired with the new action; no automatic startup renumbering or
  personal-library cleanup was performed during development.

## Chest-and-books halo logo (December 4, 2026)

- Applied the user-approved open book chest and circular gold halo to the app
  header, shared window/title-bar and taskbar icon, published executable, and
  both normal/demo shortcut definitions. Preserved the approved transparent
  1254 × 1254 PNG byte-for-byte as an embedded WPF resource. The header uses a
  48-pixel mark beside the existing name, with an accessible image label.
- Added a tracked Windows ICO with nine transparent PNG frames (16, 20, 24, 32,
  40, 48, 64, 128, 256 pixels) and a Windows-only maintenance script that rebuilds
  it from the PNG without extra dependencies. Verified every frame's dimensions,
  directory bounds and transparent corners, source SHA-256 equality, and
  byte-for-byte reproducibility. Regenerated and inspected both repository
  shortcuts and extracted the published executable's icon to verify the artwork.
- All 355 existing synthetic checks passed. Release build passed with zero
  warnings/errors and the self-contained Windows publish passed. Restricted
  NuGet vulnerability requests initially failed; the retries with network access
  passed. In the published app's isolated TEST PROFILE, visually verified the
  header/title-bar mark in both light and dark mode and confirmed Settings showed
  `.local/branding/ui-profile/profile`. Closed the verification app afterward;
  no normal profile or personal import was used. Logs and icon inspections remain
  ignored under `.local/branding/`.
- Repeated all 355 checks, the zero-warning Release build and local Windows
  publish in an isolated logo-only checkout after another chat changed the
  shared checkout's branch and source. Committed only logo code/assets/docs on
  `codex/scrinium-halo-logo`, preserving the other task's branch and edits.
- Updated README and design notes and added the branding guide with user-facing
  restart/shortcut-refresh steps, asset locations, provenance and maintenance.
  The approved art is raster rather than a vector master; small Windows icons
  retain the silhouette with less book detail. No high-DPI sweep was performed.

## To-read reason ratings (December 4, 2026)

The initial dropdown interface described here is superseded by the clickable
star tab below; the saved ratings and sortable table columns are preserved.

- Added independent optional 1–5 whole-star grades for Personal interest to me,
  Feel obligated to read, and Wider Canon material. Find the three star selectors
  under Book & editions → To-read reasons, below To-read groups; Save & close
  saves them. Unrated clears an individual grade. Star-only changes participate
  in the editor's unsaved-change prompt.
- My Books shows sortable Interest, Obligation, and Canon columns plus the full
  criterion names in Sort by. Sorting applies across all filtered records before
  paging, with unrated last in either direction. Existing documents without the
  fields remain unrated. Grades stay independent of the overall book rating,
  queue position, and recommendation scores, and survive status changes,
  Goodreads imports, Calibre refreshes, backups and reopening. Duplicate merges
  fill missing grades, prefer the surviving book on conflicts and retain the
  other grades in private notes. Saved changes use existing book change history.
- All 377 executable checks passed, including 22 added checks for persistence,
  each field's range rejection, failed-save preservation, clearing/history,
  status changes, older documents, backup/restore, reopening, full-library
  sorting/paging in both directions, merge conflicts and both import sources.
  Release build passed with zero warnings/errors. NuGet vulnerability access
  required a network-enabled retry; a new check's expected history display for
  null was corrected before the successful run.
- In isolated `.local/to-read-reasons-ui`, verified the TEST PROFILE banner,
  selected grades 5/1/3, checked the unsaved-edit prompt for star-only edits,
  saved and inspected the immediate table refresh, sorted through the Interest
  header, reopened the saved grades and cleared only Obligation. Closed the app
  afterward. No normal profile or personal imports were used. Logs and fixtures
  remain ignored under `.local/`. README, browsing guide and design were updated.
  Batch grading, grade filters, and recommendation weighting are not included.
  Packaging and launch behavior did not change, so publish was not required.

## Clickable To-read stars (December 4, 2026)

- Moved the three reason ratings into their own **To-read reasons** editor tab.
  Each row has five large clickable stars, hover preview, a numeric saved grade,
  and Clear. Clicking a star or Clear saves that reason immediately; closing
  the editor without Save & close keeps those ratings. Keyboard Tab and
  Space/Enter can activate the star buttons. Existing saved grades are retained.
- Immediate saves update only the selected stored field and UpdatedAt, with
  change history in the same SQLite statement. They preserve other saved/raw
  metadata and do not capture unfinished or invalid editor drafts. Equal grades
  are a no-op. Other editor fields still use Save & close and their discard
  prompt explains that saved ratings remain. New books must first be saved and
  reopened before grading; disabled stars explain this requirement.
- All 385 executable checks passed, including eight new checks for independent
  immediate saves, current saved metadata versus invalid drafts, preservation
  of unknown raw fields, field-only history, repeated-click no-ops, clearing,
  invalid values/reasons and missing books. Release build passed with zero
  warnings/errors. Required scripts ran with NuGet network access.
- In isolated `.local/clickable-reasons-ui`, confirmed the TEST PROFILE banner,
  separate tab and removal of the dropdowns. Clicked 5/1/3 stars, closed using
  Cancel / close without Save & close, verified the table and reopened filled
  stars, cleared only Obligation and confirmed its immediate table update.
  Closed the test app afterward. Final raw-field preservation was refined after
  this UI run, then the full checks and Release build passed again. No personal
  profile or imports were used. Logs and synthetic data remain ignored in
  `.local/`. Updated README, browsing guide and design. Packaging and launch
  behavior did not change; publishing was not required.

## To-read-only rating visibility (December 4, 2026)

- Interest, Obligation and Canon columns and their reason sort options now appear
  only in My Books → To read. Other statuses, All, and active Entire library
  searches omit them. Current filters searches within To read retain them.
  Leaving that scope while using a reason sort resets to To-read position
  ascending, without an invalid dropdown selection or a hidden active sort.
- The editor's To-read reasons tab is hidden outside To read and its visibility
  updates immediately after a reading/status action. Saved grades are retained
  and become visible again if the book returns to To read. Existing grade
  storage, imports, backups and recommendation behavior are unchanged.
- All 385 executable checks passed; Release build passed with zero warnings
  and errors. Verified the TEST PROFILE banner in isolated
  `.local/to-read-visibility-ui`, the To read → Interest sort → Reading transition,
  the four remaining sort choices, All, Entire library search, and Current
  filters restoring the columns. Saved Interest 4, recorded a fictional completed
  reading, verified the tab immediately disappeared, returned the book to
  To read and verified its four stars reappeared. Closed the test app afterward.
  No normal profile or personal imports were used. Logs and fixtures stay ignored
  under `.local/`. Updated README, browsing guide and design. This presentation
  change required no new data migration or publish; no known task-specific gaps.

## Weighted To-read recommendation boost (December 4, 2026)

- Both Recommendations sections now add a To-read reason adjustment to existing
  positive author/topic history matches: Interest ×3, Obligation ×2, Canon ×1.
  Each filled grade contributes `weight × (stars − 3) / 6`. Blank grades add
  nothing; three stars is neutral, high grades raise and low grades lower the
  score. The fixed denominator preserves the hierarchy for partial grading.
  All-five grades add 2, interest-five alone adds 1, canon-five alone adds 1/3.
- Grading boosts rather than replaces the current algorithm. Both the original
  history score and final adjusted score must be positive. All-blank books
  retain their exact prior score and tie order. Snoozes, dismissals, exclusions,
  completed readings, ownership eligibility, the ten-pick/one-author limits and
  the owned section's preference for distinct titles remain in effect. Reason
  grades on completed books do not train taste; Discovery scoring is unchanged.
- Recommendation tooltips and accessibility help explain whether priorities
  raise or lower a match separately from finished-book evidence. Tooltip text
  wraps to its existing width. The reason tab explains the weights and neutral/
  blank behavior. README, browsing guide and design document the workflow,
  formula, partial-grade examples and the continuing need for history evidence.
- All 399 executable checks passed, including 14 focused additions covering
  neutral/blank equivalence, partial-grade hierarchy, all-five versus a 3.5
  average with interest five, low grades, positive-match thresholds, additive
  versus replacement ranking, owned picks, author selection, exclusions and
  absence of mutation/evidence leakage. Release build passed with zero warnings
  and errors, including a final rebuild after tooltip wrapping.
- In isolated `.local/to-read-recommendations-ui`, verified the TEST PROFILE
  banner, the new reason-tab guidance, immediate interest-five save, a fictional
  title moving from second to first after editor closure and the adjustment
  explanation attached to its recommendation alongside unchanged history
  evidence. Closed the test app afterward. No normal profile or personal imports
  were used. Logs and fixtures remain ignored under `.local/`. No migration or
  packaging/launch change was needed; publish was not required. This validates
  ranking mechanics, not recommendation quality on the personal library.

## One-time missing page-count cleanup (December 4, 2026)

- At the user's request, filled 447 previously blank edition counts across 426
  books in the active personal profile. This includes 396 editions displayed in
  My Books and 51 additional editions, including ones used by reading history.
  Eleven selected-edition blanks remain: five explicitly skipped by the user and
  six without reliable pagination or an identifiable collection/edition. No
  existing count was replaced and no book or edition was created or merged.
- Researched ISBN/title/author matches through targeted Open Library metadata,
  publishers, libraries and other book records. Reused known counts from saved
  editions and inspected local PDFs/EPUB metadata where useful. The user approved
  counts from other editions. Reviewed volume/collection scope and rejected
  audio-disc item counts, abridgments, unrelated study guides and partial volumes.
  Counts from alternate editions remain representative; catalog numbering and
  total publisher pages can differ. Ambiguous metadata was retained for later
  cleanup rather than silently correcting titles or authors.
- Refreshed the read-only baseline before saving to preserve concurrent personal
  metadata edits. Acquired the normal profile lock, verified the complete
  pre-cleanup backup, checked every original record for staleness, and applied all
  count changes in one transaction. Only the targeted PageCount fields and book
  UpdatedAt timestamps changed. Verified all 795 books, per-book change history,
  unchanged settings and existing counts, database integrity, and 1,208 existing
  profile files by SHA-256. The saved store reopened successfully.
- Synthetic validation passed for multiple editions, existing-count/exclusion
  preservation, unknown JSON fields, personal writing and settings, change
  history, stale-plan rejection, reapplication rejection, rollback and verified
  backups. Every proposed resulting book also passed application validation.
  No app behavior or package changed, so full app checks/build/publish and UI
  automation were not repeated for this assisted data operation.
- Retained source links, matched ISBNs, alternate-copy notes, local PDF hashes,
  changes and unresolved reasons in a private profile metadata report. A verified
  completed-profile backup includes that report. Private baseline snapshots,
  research, helper code, synthetic fixtures, readable report and verification
  records remain ignored under `.local/page-count-cleanup/`. Personal inventory,
  source material and backups are not committed. Updated the browsing guide with
  refresh, inspection, provenance and correction steps; existing README links
  already point to that guide. Documentation is committed on its own task branch
  in an isolated checkout to preserve unrelated development in the main checkout.

## Active branch consolidation (December 4, 2026)

- Consolidated the outstanding task history on `codex/consolidate-active-work`:
  To-read reason ratings, immediate stars, scoped visibility and weighted
  recommendations; the chest-and-halo logo; and the page-count cleanup
  documentation. Transfer verification, the full rebrand and consecutive
  To-read order were already ancestors. Fetched remote references before review;
  all existing local and remote branch tips are included in the combined history.
  Original task branches and their worktrees remain available as history.
- Retained both sides of the implementation-note conflicts. The uncommitted
  logo files in the main checkout duplicated the committed logo branch; verified
  every tracked and new file against a safety stash after merging. That stash
  remains as a local recovery copy. No unrelated edits were discarded and no
  personal profile, source library or cleanup data was imported or changed.
- All 399 synthetic executable checks passed. The Release build passed with
  zero warnings/errors and the self-contained Windows publish passed. The initial
  restricted check build exited without diagnostics; the retry with normal SDK
  and NuGet access passed. Logs and fixtures remain ignored under `.local/`.
  UI automation was not repeated for this integration; the merged features'
  isolated TEST PROFILE verification is recorded in their sections above.
- Continue using the repository-root **Scrinium** or **Scrinium - Demo** shortcuts;
  they now build the combined source. Close and reopen an already running app
  to load it. The local package at `artifacts/Scrinium/Scrinium.exe` was refreshed.
  Existing README and feature guides describe the combined user workflows;
  no additional application behavior or data migration was introduced here.
  Consolidation is local; no branches were pushed or deleted.

## Documentation alignment (December 4, 2026)

- Replaced the first-build README walkthrough with a current overview of all
  eight screens, a short add/read workflow, guide links and explicit limits.
  Added practical setup/profile/backup, reading/goals/recommendation, import/
  metadata and statistics/purchase guides under `.docs/`.
- Expanded the My Books guide for editions, covers, ownership, batch changes
  and duplicate review; moved its assisted cleanup history after everyday
  instructions while retaining existing anchors and provenance. Reconciled
  bibliography graph colors and optional single-source scope, the text-save
  button label, and reading/date versus independent-star save behavior. Linked
  the existing focused guides into the current documentation path.
- Added a current implementation snapshot above the historical delivery log
  and clarified partial stage completion. Updated the design's current Settings,
  storage and graph descriptions while retaining its approved roadmap and
  source history. Planned features and historical assisted operations remain
  explicitly separate from available app workflows.
- Validation comprised comparison with current UI/source labels, scripts,
  storage/import/backup code and domain rules, and diff review. Documentation
  checks passed for 16 Markdown files, 116 local links/anchors, three PowerShell
  example blocks and 18 script references, including code-fence/conflict scans;
  56 documented navigation/action labels matched their current source files.
  No app behavior, package or profile changed, so the app check/build/publish
  scripts and UI automation were not
  repeated. The preceding 399-check integration validation remains the latest
  application run. Work stayed on `codex/consolidate-active-work`.

## Assisted physical MSRP cleanup (December 8, 2026)

- At the user's request, filled 150 blank physical-edition MSRP values across
  150 books in the active personal profile. Used 93 reviewed print-price records
  and 57 library-based estimates. Two prices are exact current ISBN matches;
  148 are explicitly estimated, including comparable editions, historical list
  prices and library-based values. No e-book MSRP was added, no existing MSRP
  was replaced, and no book or edition was created or merged. Holdings and
  purchase records were preserved.
- Researched public publishers, print distributors and retailer list-price
  records, including Japanese publisher prices. Reviewed title, author, format,
  language and volume scope; rejected misleading workbook, language, related
  cookbook, bicycle and regional field-guide matches. Preserved source URLs,
  matched ISBNs and notes in a private audit. Library-based estimates use up to
  five researched or previously recorded physical-title prices in the same broad
  category, ranked by page-count distance and known binding, converted at the
  existing November 16 rate snapshot and rounded to CAD $0.50. New estimates do
  not recursively become comparison inputs. These are approximate retail
  equivalents, not claimed original publisher prices or resale valuations.
- Lifetime coverage changed from 196 included / 283 missing to 346 included /
  133 missing, with CAD $12,747.87 and 271 estimated items. Current-library
  coverage is 340 included / 133 missing, CAD $12,533.50 and 269 estimated items.
  Four owned physical editions remain blank because their identities lack useful
  author/edition/pagination information. The remaining headline blanks also
  include digital entries; financial-statistics scope was not changed.
- Synthetic validation passed for independent physical/digital editions,
  multiple print editions, existing-price and exclusion protection, decimal and
  boolean persistence, invalid prices, unknown JSON fields, personal metadata,
  settings, history, stale/repeated plans, rollback and verified backups. Every
  proposed resulting book passed application validation. A full database-copy
  rehearsal reproduced the screenshot's starting totals and the final results.
- Acquired the live profile lock, rechecked the baseline, created and verified
  a full pre-operation backup, and saved the changes in one transaction. Verified
  the intended MSRP/provenance fields and UpdatedAt only, all 796 books, settings,
  change history, database integrity and SHA-256 preservation of all 1,212 existing
  non-database profile files. Reopened the store successfully and verified a
  completed-profile backup including the private metadata report. Independent
  verification passed against the baseline and backup: all 450 existing MSRP
  editions and 257 digital-holding editions were unchanged, all 3,128 prior
  history rows were preserved, and exactly 150 history rows were added. Schema
  and settings were unchanged.
- Updated the statistics guide with refresh, inspection, correction, audit and
  backup instructions and the scope/estimate limitations. Existing README links
  remain accurate. No app behavior, packaging or launch changed, so the full
  app check/build/publish scripts and UI automation were not repeated for this
  data operation. Helper code, research, inventory, reports, synthetic fixtures,
  rehearsal and verification stay ignored under `.local/msrp-cleanup/`; personal
  inventory, profile data and backups are not committed.

## Explicit zero e-book MSRP (December 8, 2026)

- At the user's request, set 282 separate e-book editions across 277 books to
  explicit CAD $0 MSRP: 141 blank and 141 previously positive values. Reviewed
  saved e-book holdings, linked Calibre editions and edition-specific digital
  binding/labels. At the user's direction, the two editions shared between
  physical and e-book ownership retain their physical prices. No edition was
  created/split, and no holdings, purchase prices paid or reading records changed.
- Cleared stale source URLs, source ISBNs and estimated-price flags on the
  zeroed editions, following manual MSRP editing semantics. Prior amounts and
  evidence remain in per-book change history and a private metadata audit.
  These zeros are a personal valuation choice, not researched publisher prices
  or an assertion about acquisition cost. The existing missing-price lookup
  preserves a recorded zero; future e-book editions are not automatically zeroed.
- Lifetime MSRP now totals CAD $8,847.76 with 473 included / 6 missing and 159
  estimated items; Current library totals CAD $8,633.39 with 467 included /
  6 missing and 157 estimated items, at the existing rate snapshot. The remaining
  six slots are four unidentified physical editions and the statistics' two
  additional shared-format entries. Their physical MSRP is preserved. Recorded
  spending is unchanged at CAD $1,373.43. Zero values participate in the existing
  average; this data operation did not change financial-statistics scope.
- Synthetic checks passed for blank/positive e-book prices, clearing stale
  provenance, multiple editions, physical/shared/audio/unknown-format protection,
  purchase-price and unknown JSON field preservation, settings and history,
  rollback, stale/repeated plans, already-zero no-ops and verified backups.
  All proposed books passed application validation. A full database-copy
  rehearsal passed and reproduced the expected totals before the live update.
- Held the live profile lock, verified a full pre-operation backup and the
  unchanged planning baseline, then updated all books in one transaction.
  Verified only the five MSRP/provenance fields plus UpdatedAt changed, all
  796 books reopened, settings/history and database integrity passed, and all
  1,213 existing non-database profile files retained their SHA-256 hashes.
  Verified a completed-profile backup including the audit. Independent
  verification passed: all 282 e-book editions are zero, all 639 non-target
  editions (including 220 with physical ownership/non-loan copy evidence) are
  unchanged, all 3,278 prior history rows are preserved and exactly 277 book
  changes were added. Schema and settings were unchanged.
- Updated the statistics guide with current totals, the explicit-zero meaning,
  shared-format and average-counting limits, correction steps and audit/backup
  locations. Existing README links remain accurate. No application behavior,
  packaging or launch changed, so full app check/build/publish and UI automation
  were not repeated. Synthetic fixtures, helper code, inventory, rehearsal and
  private verification remain ignored under `.local/ebook-msrp-zero/`; no
  personal inventory or profile data is committed.

## Format distributions and spending breakdowns (December 8, 2026)

- Added **Read titles by format** and **Library copies by format** pies below
  Lifetime pages read in Statistics. As requested, read titles count once across
  rereads, including undated/borrowed completions, with separate physical, e-book,
  both-format, audio, mixed and unknown/ambiguous slices as needed. Ordinary
  reading-statistics exclusions apply. Use the editions linked to completed
  readings, not the currently selected edition. Derive format from edition labels,
  source binding/Calibre references and ownership/copy evidence; no format data is
  rewritten. Conflicting or incomplete evidence remains uncertain.
- Library distribution counts each held physical copy and each owned digital
  edition in each owned format, including both when owned in both. Gifts and
  special collections contribute; sold copies, loans and excluded books do not.
  Legacy Physical ownership without copy history represents one copy. This is a
  current ownership distribution independent of the purchase tabs' lifetime scope.
- Added **Spent on new books**, **Spent on used books**, unknown-condition
  spending and a **Spending by purchase place** money pie in both Lifetime and
  Current library purchase tabs. Existing count pies remain. All spending uses
  actual price paid and the existing exclusion, gift, loan, sold/held and CAD-rate
  rules. Normalize vendor case/spacing, retain unassigned spending, disclose
  missing/pending-conversion amounts, count recorded zeros and never use MSRP as
  purchase cost. Zero/missing-only vendor groups stay listed without empty arcs.
  Group totals round independently to cents; minor conversion-rounding differences
  from the overall total remain possible.
- Extracted the existing pie renderer for count and money charts, with wrapping
  legends, bounded legend scrolling, tooltip/accessibility slice detail and
  handling for empty data, zero groups and a single positive slice. Existing
  purchase count charts retain their count/coverage meaning.
- All **412 synthetic executable checks passed**, including 13 new checks for
  distinct finished titles, rereads in both formats, reading versus selected
  editions, Calibre/print metadata, uncertainty, exclusions, held/sold/gift/loan
  copies, empty data, non-mutation, vendor normalization, unknown groups, actual
  versus MSRP spending, currency/zero/missing coverage and current/lifetime scope.
  `scripts/build.ps1` passed with zero warnings/errors, and
  `scripts/build.ps1 -Publish` refreshed the self-contained local Windows package.
  The initial restricted check could not retrieve NuGet vulnerability data; its
  network-enabled retry passed. No remote publishing or personal profile writes
  were performed.
- In `.local/format-spending-ui/data`, confirmed **TEST PROFILE** and the isolated
  path in Settings. Visually verified both format pies and count/money purchase
  charts in light and dark modes, explicit zero-price vendor legend, unknown
  vendor/condition spending and the two purchase scopes. Fictional new spending
  was CAD $36 in both scopes; used spending changed from $36 lifetime to $30
  current after excluding a sold copy, with the vendor amount changing from $16
  to $10. Closed the test app afterward. No high-DPI sweep or personal-library
  format-quality audit was performed; recorded edition evidence remains a limit.
- Updated README, the statistics guide and design notes with locations, counting
  rules, editing steps and coverage limitations. Reopen the app through the usual
  shortcut or local package to load the new Statistics screen. No schema migration
  was needed. Synthetic helper/data and local verification remain ignored.

## Compact yearly Goals list (December 8, 2026)

- Replaced planned-book cover cards, multi-line metadata and permanent removal
  buttons with compact **Title — Author** text rows. The author uses muted text,
  missing authors add no separator, and long entries wrap. A right-aligned
  checkmark appears only when `ReadingGoals.Completed` is true for the displayed
  year. The check is read-only; title selection still opens the book editor.
  Completion calculation, date/year-only/undated rules, plan storage, sorting,
  search/add and the independent numeric challenge are unchanged.
- Limited Goals content to 1,100 device-independent pixels to avoid stretching
  rows across very wide windows. Moved **Remove from year** into each row's
  right-click/Shift+F10 menu and added brief usage guidance. Retained a visible
  keyboard focus border and accessible title/author/year-specific completion
  descriptions. Removal uses the existing plan-only save, preserving the book
  and its reading history.
- All 412 existing executable checks passed, including date/year-only/undated
  completion and plan preservation checks. Release build passed with zero
  warnings/errors. The local self-contained Windows package was refreshed with
  `scripts/build.ps1 -Publish`. The initial restricted build could not retrieve
  NuGet vulnerability data; the network-enabled retry passed. No new tests were
  added for this presentation change; the underlying goal rules were unchanged.
- In isolated `.local/compact-goals-ui/data`, confirmed **TEST PROFILE** and the
  profile path in Settings. Verified compact layout and checkmark contrast in
  light/dark modes, long text wrapping, omitted blank author, and a 2026 → 2027
  switch moving the only checkmark from an exact-date title to a different
  year-only completion. Undated and other-year readings remained unchecked.
  Verified right-click and Shift+F10 menu availability and visible keyboard row
  focus. Closed the test app. No personal profile writes, high-DPI sweep or
  normal-library layout audit were performed; fixtures remain ignored locally.
- Updated README, design and the reading/goals guide with the compact list,
  checkmark meaning and the new removal-menu steps. Reopen Scrinium and choose
  Goals to use the layout. No data migration or remote publishing was needed.

## Branch consolidation and cleanup (December 8, 2026)

- Fetched GitHub references and verified that every local and remote branch tip
  was already an ancestor of the compact Goals commit (`7f33ca9`). Advanced
  `codex/consolidate-active-work` to that commit with a fast-forward, preserving
  the existing feature commits and merge history. No conflict resolution or
  application code changes were needed. This includes the earlier logo,
  To-read ratings/order and page-count work, current documentation, MSRP cleanup
  records, format/spending statistics and compact Goals.
- Deleted nine fully merged local task branches using Git's safe branch deletion:
  `codex/compact-goals-list`, `codex/ebook-msrp-zero`,
  `codex/format-spending-statistics`, `codex/personal-page-count-cleanup`,
  `codex/physical-msrp-cleanup`, `codex/scrinium-halo-logo`,
  `codex/scrinium-rebrand-and-to-read-order`, `codex/to-read-motivation-ratings`
  and `codex/verify-project-transfer`. Their commits remain reachable from the
  consolidation branch. Retained `main` as the GitHub baseline. The clean logo
  and page-count auxiliary checkouts now have detached HEADs at their original
  commits; their files and the existing safety stash were preserved.
- All **412 synthetic checks passed**, the Release build passed with **zero
  warnings/errors**, and `scripts/build.ps1 -Publish` successfully refreshed the
  self-contained Windows package. The initial restricted check failed to reach
  NuGet vulnerability data; the retry with network access passed. The combined
  diff passed `git diff --check`. Logs and the original branch-tip inventory
  remain ignored under `.local/branch-consolidation/`. No UI verification was
  repeated because the source is identical to the already verified latest
  feature branch. No personal profiles or source data were read or changed.
- The checkout was left on `codex/consolidate-active-work` for review. GitHub
  pull request [#3](https://github.com/DrakeFinlay/Scrinium/pull/3) later merged
  that branch into `main`.

## Assisted library cover backfill (December 14, 2026)

- Added 120 missing covers to the active 796-book library. Found 109 published
  images using saved ISBNs and Goodreads IDs, Open Library and Google Books,
  and publisher and bookseller listings. Reviewed the thumbnails for title,
  contributor and volume and rejected mismatched books, stock images and
  illegible scans. When the selected edition could not be confirmed, kept the
  image marked as an alternate cover.
- For books with no reliable published image, saved a **Library title cover**
  using the existing title and available author. There are 11 of these images,
  and every book shown in My Books now has a usable cover. Select
  **My Books → Refresh library → Covers** to see them. The
  [library browsing guide](LIBRARY-BROWSING.md#editions-covers-and-ownership)
  explains how to replace any cover.
- Passed synthetic checks for WPF decoding, selected-edition targeting, rollback,
  repeat protection and verified backups. Rehearsed the exact update against
  an isolated copy of the database and covers.
- Verified a full backup before saving the 120 cover changes in one transaction.
  Independently compared the active profile with the backup. All prior history,
  book and edition IDs, personal fields, settings and 1,214 existing profile
  files were preserved. The new images decoded in WPF and the database passed
  its integrity check. The per-book audit is in
  `profile/metadata/cover-backfill-20261214.json` within the active data folder.
  Profile data, research and verification helpers stay outside Git. This was
  a data update, so the application check, build and publish scripts were skipped.

## GitHub pull request branch (December 14, 2026)

- The pending cover-backfill documentation (`6236a06`) is on
  `codex/scrinium-updates`, the only local task branch. Local `main` matches
  GitHub's `main` at the pull request #3 merge.
- In a terminal in the Scrinium folder, run
  `git push -u origin codex/scrinium-updates`. On GitHub, open a pull request
  with `main` as the base and `codex/scrinium-updates` as the compare branch.

## Deliberate limitations and follow-ups

- Stage B broader catalog coverage, estimated lifetime words and book-stack
  height, quotation/vocabulary capture, and accepted citation relationships
  remain planned. Calibre custom column mapping remains deferred.
- Description and review interpretation, embeddings, and broader catalog
  discovery remain later recommendation work. Direct PDF extraction, automatic
  external Markdown watching, visual browsing modes beyond the table and cover
  grid, broader citation identifiers/part grouping, and Anki integration remain later stages.
- Initial backups contain complete profile copies. The retention policy keeps 14
  daily and 4 weekly archives; manual/pre-restore archives are retained. Large-source
  deduplication remains deferred; backups still copy the complete retained evidence.
- Open Library online lookup and downloading new covers require an internet
  connection. The published app and installed metadata index work offline.
- No 10,000-book benchmark, startup timing, high-DPI sweep, or recommendation-quality
  evaluation has been performed. The design's performance targets remain unmeasured.
- Contributor names use an editable display string. Structured ordered
  contributor roles and broader date precision/provenance remain planned.
- Settings live inside `personal.sqlite`. The optional Open Library
  index lives under `resources/open-library.sqlite` outside profile backups.
- Publication year fields accept signed years. Completion dates support exact
  dates, year-only finishes, or an unknown date. Start dates accept exact dates
  or an unknown date.

New normal profiles use `%LOCALAPPDATA%/Scrinium`; existing installations retain
`%LOCALAPPDATA%/PersonalLibrary` when no Scrinium database exists. Synthetic/test
profiles stay under ignored `.local/`; they are never copied into the normal profile.
