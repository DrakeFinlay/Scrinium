# My Books, editions, and To-read priorities

[App overview](../README.md) · [Editor and reading](READING-AND-GOALS.md) · [Imports and covers](IMPORTS.md)

Use this guide for current browsing, ordering, reason grades, groups and batch
changes. [Earlier assisted cleanups](#earlier-assisted-cleanups) are retained at
the end as historical operations on an existing personal library.

My Books initially opens **To read** in a compact **Table** with no cover images.
It loads the first 50 matching books, with the total shown above the table. This
keeps normal browsing small even when the library is large. Filters and sorting
apply to the entire library before those 50 books are chosen.

The default order is **To-read position**, ascending: 1, 2, 3, and so on.
Choose **Descending** to reverse it, or click the **Position** header again.
Blank positions remain last in both directions. The table also shows **Date
added** and can sort by that date, Title, or Author. Date added is the known
library-addition date, not the date of the latest edit or a later status change.

When adding a new **To read** book through **+ Add a book**, leave **Book &
editions → To-read position** blank to append it after the highest numbered
To read book. An empty list starts at 1; a highest position of 37 produces 38.
The assigned number appears after saving. Enter a positive whole number to use
a specific position. Adding or editing a position does not renumber other books.
Imported or previously saved unknown positions remain unknown unless you edit them.

### Automatic order after removal

When you remove a book from **To read**, the remaining numbered books are
renumbered **1, 2, 3…** in their existing order. Deleting number 1 makes the old
number 2 become 1; deleting a middle item closes that gap. In a consecutive list,
deleting the last item leaves earlier numbers alone. This also applies when you start reading a
book, change its status, exclude it, remove several books, or merge duplicates.
Deletion/status changes and renumbering save together, including change history.

Renumbering covers the full To-read list, even if you are viewing only one shelf,
group, search, or the first 50 books. Other statuses, excluded books, and blank
positions are not numbered. Shifted positions become local choices so a later
Goodreads refresh preserves them.

To fix gaps already present from earlier removals, open **My Books** and choose
**Renumber To-read order** beside the sort controls. Scrinium verifies a complete
profile backup before changing anything, then refreshes the list and reports the
number of changed books. Equal old numbers retain their displayed title order.
Running it again on a consecutive list makes no changes. Your normal browsing
filters do not limit this action. Books and personal writing are preserved.

On **Home**, **Recently changed books** fills the available column height. Its
heading stays visible while the ten recent entries scroll independently of the
currently-reading list when necessary.

## Filter by status, shelf, and group

1. Choose a reading status on the far left: **To read**, **Read**, **Reading**, or
   another category. **All** includes all statuses.
2. Choose a shelf such as **history** in the **All shelves** menu above the table.
   Only books in both the selected status and shelf appear. Selecting **Read**
   now switches from To read history books to Read history books, keeping history.
3. Optionally select a **To-read group** to narrow the same results further.
   **All shelves** and **All to-read groups** remove their respective filters.

A shelf is independent of reading status: an Unclassified book can still belong
to history, and shelves can overlap. Edit comma-separated **Shelves** in the book
editor; existing names are suggested and new names are accepted. To-read groups
are a separate set of overlapping project/reading-list labels, described below.

Choose **Show all books** to load every book matching the current filters;
**Show first 50** returns to the short list. Changing status, shelf, group, or
search returns to the first 50. Select All statuses and All shelves/groups before
Show all books if you want the whole library.

The search field is always visible above the filters. Enter a title, author, or
ISBN. **Entire library**, the default search scope, searches all saved books
before the 50-result limit, even if To read or a particular shelf/group is
selected. While text is entered, status, shelf, group, and missing-cover filters
are bypassed; **Show excluded records** still controls excluded books. Choose
**Current filters** to search only the selected status/shelf/group range instead.
Clear the search to return to browsing with the selected filters. Search does not
require loading all books first. **Show all books** expands the matching results.

Use the shelf and group menus for subject/project filtering. Sorting is available through
the Position/Date added/Title/Author headers or the sort controls. Drag column edges to resize them;
hover a truncated value to see the full title, shelf list, or group list.

Double-click a table row or select it and press Enter to open the book editor.
Closing the editor refreshes saved values while keeping your view, so status
changes and shifted To-read positions appear immediately. **Refresh library**
reloads saved values while keeping filters and the current result limit.
**Covers** remains available with
the same filters and result limit. **Display…** controls the cover layout and fonts.
View and filter choices last for the app session; a new session starts at To read
and Table.

## Editions, covers, and ownership

The book editor's **Book & editions** tab selects the edition used for the next
reading. Existing readings keep their own edition links. Use **+ Add another
edition**, edit ISBN/publisher/language/year/pages, and **Save & close**. Unknown
values can stay blank. The work's original publication year is separate from
the edition publication year; negative original years represent BCE dates.

Physical, Ebook and Audiobook holdings are independent of reading status.
**+ Add physical copy** records individual purchases, gifts, loans and sold
copies. See [copies and purchase details](STATISTICS.md#record-editions-copies-and-purchase-details).

The Table loads no cover images. Covers and other screens use a locally available
cover from the selected edition, with another saved edition as fallback and a
placeholder when none is usable. **Missing local cover** filters by cover-file
availability. Use **Find metadata or a cover…** or **Choose cover image…** in
the editor, or [Find covers and MSRP](IMPORTS.md#metadata-covers-and-the-offline-catalog)
for a library-wide lookup. **Display…** saves cover-column count and title/detail
font sizes; narrower windows fit fewer columns. Cover Flow is not implemented.

After an assisted cover update, select **My Books → Refresh library → Covers**
to see the saved images. A cover labeled **Library title cover** is a local
identification image carrying the book's title and its author when available.
To replace it or use a different jacket, open the book, choose **Choose cover
image…**, select your image, then select **Save & close**. Published images from
another edition are identified in the cover's tooltip.

## Positions, dates, and Goodreads recovery

Open a book and edit **Book & editions → To-read position** or **Date added to
library**. Positions must be whole numbers starting at 1; leave unknown values
blank. Dates use `YYYY-MM-DD`. Save with **Save & close**. Position is relevant
to To read and is retained when the status changes. Equal ranks keep a stable
title order; editing a rank does not renumber the other books. Your local edits,
including a deliberately cleared rank/date, are preserved by later imports.

Goodreads imports read `to-read (#N)` from **Bookshelves with positions** and
**Date Added**. Positions on subject shelves or a separate Japanese To-read
shelf are not invented into a global rank. Missing or invalid values stay blank.
Existing source-managed values can update on later imports; local corrections
remain yours. A newly created local book gets today's date, while older books
without reliable source dates remain undated.

For older imports, open **Settings → Recover saved Goodreads order and dates…**.
The preview counts missing fields available in the Goodreads source fields
already stored on each book. Confirm to make a verified backup and fill those
fields only. It does not re-import statuses, ratings, reading records, notes,
covers, or ownership. It is safe to preview again; filled fields are not replaced.
The recovery itself is recorded in **Change history** in each book's editor.

## Grade your reasons for reading

In **My Books → To read**, open a book (double-click its row), then select its **To-read reasons**
tab. Click a star in each row to choose a separate grade for:

- **Personal interest to me** — how much you want to read it.
- **Feel obligated to read** — how strongly you feel you should read it.
- **Wider Canon material** — how much it belongs to the wider canon you want to cover.

Each accepts 1–5 whole stars: 1 is low and 5 is high. Clicking the fourth star
sets 4/5; the row fills four stars and displays **4/5 · Saved**. Changes save
immediately and remain saved when you close the window. Use **Clear** beside a
row to return that reason to **Unrated**. Clicking the same star keeps the grade.
Hovering previews a grade; it saves only when clicked. Stars also work with
Tab and Space/Enter on the keyboard.

Rating a reason saves only that reason, even if other tabs contain unfinished
or invalid edits. Other edits still require **Save & close**. Closing without
saving those edits prompts before discarding them; already saved ratings stay.
For a brand-new book, use Save & close first, then reopen it to grade its reasons.

Only the **To read** library table shows **Interest**, **Obligation**, and **Canon** columns
and their sort options. Other statuses, All, and active Entire library searches
hide them. Choose **Current filters** to search within To read and keep the ratings
visible. Leaving this view while sorting by a reason resets sorting to To-read
position ascending. The editor's To-read reasons tab is hidden when the book is
outside To read, including immediately after starting a reading. Returning the
book to To read reveals its saved grades again.

Click a column header or choose the full criterion name under **Sort by**;
choose **Descending** to bring the highest grades first. Sorting covers all
matching books before the first-50 limit. Unrated books stay last in either
direction. Scroll horizontally if a narrow window hides columns. Shelf and
to-read group filters still work with this sorting.

For example, grade a book Interest 5, Obligation 1, Canon 2 when enthusiasm is
your main reason; another might be Interest 2, Obligation 4, Canon 5. These
grades are independent of your overall book rating and do not change queue
positions. They adjust recommendation scores as described below. They remain saved,
but hidden outside To read, after status changes,
Goodreads imports and Calibre refreshes, and appear in Change history/backups.
When merging duplicates, the surviving book's grades win; missing grades fill
from the other book, with conflicting grades retained in Private notes.
Edit grades one book at a time; batch grading and grade filters are not available.

### How grades affect recommendations

After grading a book, close its editor and open **Recommendations**. Both **Top
picks from To read** and **Owned and unread** add a weighted adjustment to the
existing author/topic match score. Personal interest counts three times,
obligation twice, and canon once. Three stars is neutral; four/five raise the
score and one/two lower it. Blank criteria contribute nothing. A completely
ungraded book keeps its original score and tie order.

For each filled criterion, subtract 3 from its stars, multiply by its weight,
then add those contributions and divide by 6 (the total possible weight).
The fixed denominator keeps a lone interest grade stronger than a lone canon
grade. No grade is invented for a blank criterion.

With equal author/topic evidence:

| Grades: Interest / Obligation / Canon | Score adjustment |
| --- | --- |
| 5 / blank / blank | +1 |
| blank / 5 / blank | +0.67 |
| blank / blank / 5 | +0.33 |
| 5 / 5 / 5 | +2 |
| 5 / 2 / blank (3.5 average over filled criteria) | +0.67 |
| blank / blank / blank, or 3 / 3 / 3 | 0 |

The adjustment boosts the current algorithm; stronger author/topic evidence
can still outrank a book with higher grades. A positive existing history match
is required, and a score lowered to zero or below is omitted. Grading alone
does not create recommendations without matching rated, completed books.
Snoozes, dismissals, completed/excluded books, physical ownership rules, and
the one-book-per-author limit still apply. Hover over a recommendation to see
the history evidence and whether your To-read priorities raised or lowered it.
Discovery's bibliography-based leads use their existing scoring.

## Assign your own groups

Open a book and enter names in **Book & editions → To-read groups (comma
separated)**, for example `Research for a book, Further biblical research`.
Existing names are suggested. Save with **Save & close**. A title may belong to
several groups independently of its subject shelves. Group membership survives
reading-status changes, imports, and book merges. Delete a name from the field
to remove that book from the group; clear the field to remove all its groups.
A group disappears from the menu when no books use it.

For several books, enable **Bulk edit**, select table rows using Ctrl-click or
Shift-click, enter a name beside **Add to group**, then **Apply to selected**.
In Covers, use the selection controls. **Select all shown** selects only loaded
rows, so the initial selection cannot silently include books beyond the first
50. Choose Show all books first if you deliberately want the entire filtered set.
Bulk group assignment adds to existing memberships; edit an individual book to
remove memberships. Commas separate group names in the individual editor.

The fast table avoids reading cover files. Other screens still load the records
needed for their calculations, and explicitly checking **Missing local cover**
must inspect cover-file availability. No personal-data benchmark has been run.

## Bulk changes and duplicate review

Enable **Bulk edit** to show the selection and batch tools. In Table, use
Ctrl-click for individual rows and Shift-click for a range in the displayed sort
order, including descending order. In Covers, click covers to toggle selection.
**Select all shown** includes only loaded matches; use **Show all books** first
if you want the full filtered set. **Clear selection** removes the selection.
Changing filters drops selected books that leave the results.

Choose a status, enter **Add to shelf** or **Add to group**, and select **Apply
to selected**. Shelf/group additions preserve existing memberships. The Gift or
Library choice applies to each selected edition's relevant copy. Bulk Read adds
an undated completion when needed; end an active reading through its editor
before changing its status. Removing books from To read also closes numbered
order gaps across the full list, independently of the current selection limit.

**Configure selected…** offers language, publisher, author, work/edition years,
pages, overall rating, status and additional shelves. Only checked fields apply;
a checked blank clears an optional value. Edition fields affect each book's
selected edition. Review the chosen fields and use **Save to selected books**.
Unselected books and other editions remain unchanged. Reason-star batch grading
is not included.

**Review duplicates…** proposes possible pairs. **Merge two books…** lets you
search for a pair yourself; **Review selected pair…** uses exactly two selected
books. Inspect titles, authors, editions, source links and reading histories.
Choose **Combine into this record** under the record to keep, then confirm.
The app backs up first, keeps editions/history and combines shelves/groups/plans
and writing. Both histories are retained. Overlapping readings can still count
twice, so inspect them before merging. Conflicting source links, active readings
or bibliography sets can prevent a merge. There is no one-click unmerge; use
the [backup workflow](SETUP.md#back-up-and-restore) if necessary.

**Remove selected…** reviews a separate removal operation with a backup.
**Scrinium only** leaves original Calibre files in place; **Both Scrinium and
Calibre** can move linked files to Calibre's trash. See
[Calibre removal](IMPORTS.md#calibre) before choosing the combined action.

## Earlier assisted cleanups

These records describe one-time operations on an existing personal library. They
are not automatic startup behavior or features required to use a new profile.
See the implementation log for their original validation; inventory and source
reports remain private and outside Git.

### One-time numbering cleanup

The assisted December 4, 2026 cleanup assigned the 156 then-unnumbered To read
books positions **136–291**, after the existing highest position of 135. It used
their saved last-modified dates from oldest to newest, breaking date ties by title
and then book ID. Existing numbers were preserved. Assigned numbers are local
choices, so later imports preserve them. Excluded books and other reading statuses
were outside this cleanup.

To see the result, open **My Books → To read**, choose **Refresh library**, and
sort by **To-read position → Ascending**. Choose **Show all books** to see beyond
the first 50. The original dates and per-book assignments remain in the private
cleanup report; the operation records new modification times and change-history
entries. This was a backed-up, one-time data cleanup, not automatic renumbering
of existing books whenever the app opens.

### Assisted page-count cleanup

The December 4, 2026 assisted cleanup filled previously blank page counts using
matching ISBNs, publisher and library records, known counts from other saved
editions, and identifiable paginated copies. The user permitted another edition
when an exact match was unavailable. Those counts are representative: different
translations, notes, layouts, and print sizes can have different lengths. Existing
page counts and the editions selected in the library were preserved.

Open **My Books → Refresh library** to load the saved counts. Double-click a book,
open **Book & editions**, and choose an edition to inspect its **Page count**.
Counts belong to editions, including editions linked to earlier readings. Close
and reopen **Statistics** to refresh page totals; no new readings were created.
You can correct a representative count later when you have the actual copy.

The source report records the edition/ISBN used, source link or local PDF,
alternate-edition choices, and reasons for entries left blank. It is retained in
the active profile at `profile/metadata/page-count-cleanup-20261204.json` and in
the verified completed profile backup. Find the active location in **Settings**.
The readable private report remains under ignored
`.local/page-count-cleanup/page-count-report.html` in the working checkout.
Per-book **Change history** and the verified pre-cleanup backup retain the prior
values. This was a one-time data cleanup; it did not add automatic page lookup.

### Subject shelves and the one-time cleanup

A subject shelf is independent of reading status. A book can be **Unclassified**
and still belong to **history**, for example. Adding a subject does not mark it
To read, start a reading, or change its position. Several subject shelves may
overlap on the same book.

The authorized November 26, 2026 cleanup added subject memberships to selected
Unclassified and To read books. It introduced **politics-and-society** for
political institutions, public affairs and social criticism, and **education**
for schooling and educational theory. It also used the established subject
shelves. This was a one-time reviewed data operation; the app does not classify
future additions automatically.

To see the results, open **My Books**, clear the search, and select one of the
new or existing subjects from **All shelves**. Choose **To read** for that
reading list, **Unclassified** for books whose status is still unclassified,
or **All** to see both. Use **Refresh library** if the view was already open.
These are shelf names, not To-read groups.

The cleanup preserved all existing memberships, including **favorites**,
**university**, **college**, **partially-read**, and **did-not-finish**. It did
not change reading statuses, history, ownership or personal writing. Philosophy
additions used clearly explicit nonfiction philosophy; philosophical fiction
and borderline essays were left without new philosophy memberships. Older
memberships were retained even where they differ from this rule. Books without
a clear fit remain without a new subject, which is an acceptable result.

To refine a subject later, open the book, edit its shelves, and save. The
one-time operation created a verified full backup and retained a private
per-book additions report outside Git in `.local/shelf-cleanup/`.

### Reviewed duplicate cleanup

The November 26, 2026 one-time cleanup combined 26 reviewed duplicate pairs.
For 23 pairs, the Goodreads-linked record remained, with its title, status,
rating, review, selected edition, ordering and reading history preserved. Three
pairs without Goodreads links were merged only after the user approved the
surviving records and physical-copy decisions. Editions, ownership, shelf/group
memberships, plans and personal writing were carried into the retained record.

Fourteen undated markers from duplicate records are retained as **Superseded by
Goodreads import**, rather than counted as extra completed or partial readings.
The original states remain in change history and the verified pre-cleanup
backup. Bibliographies from four duplicate records were copied intact to their
retained records. Original evidence files remain intact as well.

Use **Refresh library** in My Books to reload the results. Search the retained
title, open the book, and use **Book & editions** to inspect its editions and
ownership. Its **Change history** includes events from both records. Close and
reopen Statistics or Discovery if either was open before the cleanup.

The Japanese reading goal the user wanted separate was retained. Different
authors' similarly titled works, distinct volumes, and collections containing
additional works also remain separate. The private per-pair report, decisions,
source evidence, ID mapping and verification are in ignored
`.local/duplicate-cleanup/`; the inventory is not in Git. This was a reviewed
data cleanup, not an automatic merge rule or a change to the app's normal
**Review duplicates** workflow. Future warnings still require checking identity,
volume and collection scope before merging.
