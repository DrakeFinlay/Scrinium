# Reading statistics and purchases

[App overview](../README.md) · [Reading and goals](READING-AND-GOALS.md) · [Shame stats](SHAME-STATS.md)

Open **Statistics** and scroll to the section you want. Close/reopen the page
after edits made elsewhere to load a fresh snapshot. Reading totals and ownership
totals answer different questions: borrowed books can count as completed readings,
and owning a book does not mark it read.

## Completed readings and page totals

**Lifetime pages read** sums known page counts for completed readings, including
undated completions and rereads. It discloses readings with missing page counts.
Each reading uses its linked edition, not necessarily the edition selected now
in the editor. Correct that edition's **Page count** to update derived totals;
the correction does not create another reading.

**Books completed per year** and **Pages per year** count each eligible completed
reading in its finish year. Select a year to inspect its readings. A year-only
finish counts in that year. Undated completions remain in lifetime totals and
the displayed undated count, without an invented calendar year. Missing page
counts do not reduce the book count or become fabricated zero-page books.
Partially read, did-not-finish, reference/music/art and excluded records do not
count as ordinary completed readings. Progress updates are not daily page totals.

## Publication years and highlights

**Publication year vs. completion date** plots the work's original publication
year against the reading's exact completion date. Unknown original years,
year-only finishes and undated readings are disclosed separately instead of
receiving guessed coordinates. Signed years support BCE dates. Select a dot to
open its reading; coincident dots offer the readings at that coordinate.

Choose **Full screen** or double-click the plot for a larger view. The mouse
wheel zooms publication years around the pointer while completion dates stay
fixed. **Reset zoom** restores the range; **Exit full screen** or Esc returns.

**Reading highlights** shows the oldest, longest and shortest completed books,
the five most-read author credits, and favorite authors. Favorite authors require
at least two distinct rated completed books and an average of 4.5 stars or more.
Rereads contribute to most-read counts; a book's current overall rating contributes
once to the favorite-author average. Undated completions are eligible. Author
grouping uses the saved contributor display string, not separate contributor IDs.

## E-book and physical format distributions

Find two pie charts just below **Lifetime pages read**:

- **Read titles by format** counts each eligible finished title once. Rereading
  the same title in the same format does not increase its count. Undated and
  borrowed completions count. A title with separate completed readings in print
  and e-book appears once under **Physical and e-book**. Audiobooks and other
  combinations have separate slices when present. Reference, music, art,
  unfinished and excluded records follow the normal reading-statistics exclusions.
- **Library copies by format** counts each currently held physical copy and each
  owned e-book edition. Two physical copies plus one e-book contribute three
  entries: two Physical and one E-book. Gifts count; sold copies and library loans
  do not. An older Physical ownership check without individual copy history
  counts as one copy. Audiobook holdings have their own slice. All collection
  categories can contribute ownership, while excluded books stay out.

Read formats use the editions linked to completed readings, not the edition
currently selected in the editor. Saved edition labels, source binding, linked
Calibre editions and ownership/copy evidence identify the format. A Calibre e-book
can retain a print ISBN or binding in its source metadata. Shared or conflicting
format evidence appears as **Unknown / ambiguous**, rather than choosing a format.
If any completed reading's format is uncertain, that title stays in this slice.
These are interpretations of saved edition data, not a separate historical
record of the device or physical copy actually used.

Each legend shows counts and percentages; hover a slice for the same detail.
To correct ownership, open the book's **Book & editions** tab, choose the edition
and update its ownership/copy records. For an ambiguous read edition, give its
**Edition label** a clear format where known and review which edition is linked
to the reading. Leave uncertain records unresolved instead of guessing. Reopen
Statistics after saving to refresh the charts.

## Record editions, copies, and purchase details

Open **Book & editions** and choose the edition. Physical, Ebook and Audiobook
ownership are independent of reading status. Use **+ Add physical copy** for each
copy with its own purchase year, price paid, currency, vendor and new/used condition.
The vendor field suggests previously saved names and accepts new names. MSRP is
optional, belongs to the edition and has its own currency. Supported currencies
are CAD, USD, JPY and EUR.

Mark a copy gifted or a library loan as appropriate. Gifts contribute retail
value but no purchase spending; loans do not contribute owned-library finances.
To record a sale, mark **Sold physical copy** and optionally enter proceeds and
currency. Purchase history remains. Selling the last physical copy clears
physical ownership while preserving digital holdings. Save with **Save & close**.

## Library purchases

Under **Library purchases**, **Lifetime** includes sold copies and recorded
purchases; **Current library** includes held copies/editions. MSRP and spending
are separate, and sale proceeds are shown separately from gross spending.
Multiple copies can contribute multiple amounts. Totals disclose missing prices,
estimated MSRP and amounts waiting for currency conversion. Vendor and new/used
charts summarize records with known values and show missing coverage.

Both tabs also show **Spent on new books**, **Spent on used books**, and a
**Spending by purchase place** pie with CAD amounts, percentages and coverage
for each place. These use recorded **price paid**, independently of MSRP. Gifts
and library loans are excluded. Lifetime includes sold copies and historical
purchases; Current library includes only held copies/editions. Spending is gross
purchase cost; sale proceeds remain separate.

The **Unknown condition** line retains spending that has no new/used choice, so
it does not disappear from the breakdown. **Unknown purchase place** groups
unassigned vendors. Place names combine case and repeated-space variations.
Missing prices remain missing, recorded zero prices count as included, and
foreign prices awaiting rates remain disclosed rather than becoming zero-cost
purchases. Only positive converted amounts make pie slices; zero/missing groups
remain in the legend. Converted subtotals round independently to cents and can
differ slightly from the overall total.

To improve coverage, open the book's **Book & editions** tab, choose the edition
and fill **Price purchased**, its currency, **Purchased from**, and **Purchased new or used**
for the relevant purchase/copy. Use **Save & close**, then reopen Statistics.
The existing **Bought new vs. used** and **Purchased from** pies still compare
copy/edition counts; the new spending pie compares dollars.

Foreign amounts use a dated Bank of Canada snapshot to estimate CAD totals.
When foreign amounts exist and no cache is available, opening this section
attempts a rate fetch. **Refresh exchange rates** requests a new snapshot;
offline use keeps the cached one. These are snapshot conversions, not historical
transaction-date conversions or resale valuations.

### Assisted physical MSRP cleanup (December 8, 2026)

The one-time cleanup filled 150 blank physical-edition prices in the existing
personal library. It used 93 reviewed print-price records and 57 library-based
estimates. Only two prices were exact current ISBN matches; the other 148 added
values are marked estimated. Comparable editions can differ in binding, language,
publication date or printing. Library-based estimates use the median of up to five
similar physical titles, considering broad category, pages and known binding;
they describe an approximate retail equivalent, not a verified publisher price.
No e-book price was added, and existing prices and purchase records were preserved.

At the saved exchange-rate snapshot, this physical cleanup initially changed
**Lifetime** from
196 included / 283 missing to **346 included / 133 missing**, with CAD $12,747.87
in MSRP. **Current library** shows 340 included / 133 missing and CAD $12,533.50.
These totals include previously saved values for other formats; the app's missing
count still includes digital entries. Four owned physical editions remain blank
because their saved identities are too general. The e-book zero update below
supersedes these totals. Counts can change with later edits.

To inspect or correct a value, open its book's **Book & editions** tab, choose the
physical edition and review the MSRP evidence below the amount. Library-based
values say **Library-based estimate** in that evidence and have no invented source
ISBN. Enter a better amount and currency, then **Save & close**. The per-book
**Change history** retains the earlier state.

For the complete private audit, use **Settings → Open profile folder**, open
`metadata`, and find `physical-msrp-cleanup-20261208.json`. It records the source
URLs, comparable ISBNs, estimation inputs and unresolved items. Verified backups
before and after the cleanup are in the sibling `backups` folder, with prefixes
`pre-physical-msrp-cleanup` and `physical-msrp-cleanup-completed`. The CAD estimates
used the existing November 16, 2026 rate snapshot; refreshing exchange rates
changes conversions of foreign prices, while CAD estimates remain saved amounts.
This assisted cleanup does not add a new automatic estimation feature.

### Explicit zero MSRP for e-books (December 8, 2026)

At the user's request, a later one-time update set **282 separate e-book
editions across 277 books to CAD $0 MSRP**. This includes 141 previously blank
and 141 previously positive values. E-book identity came from saved e-book
ownership, linked Calibre editions, or edition-specific digital binding/labels.
The two editions shared between physical and e-book ownership keep their
physical prices, as requested. No editions were split or holdings removed.
Purchase prices paid, physical prices, reading history and personal writing
were preserved. Old price-source ISBNs, source claims and estimated flags were
cleared on the zeroed editions; their prior values remain in Change history.

Close and reopen Scrinium, then open **Statistics → Library purchases**.
At the existing exchange-rate snapshot, **Lifetime** now shows CAD $8,847.76,
473 included and 6 missing; **Current library** shows CAD $8,633.39, 467 included
and 6 missing. The six missing slots represent four unidentified physical
editions plus the statistics' additional entries for the two shared-format
editions. Their physical MSRP remains recorded. The statistics calculation
itself was not changed. Zero values count as included and participate in the
displayed average; the average is not limited to priced physical books.

The explicit zeros record the user's chosen treatment of e-book MSRP. They do
not assert that an e-book was free or change its price paid. To inspect or revise
one, open **Book & editions**, choose the e-book edition, edit **MSRP** and its
currency, then **Save & close**. A zero is a saved amount, distinct from a blank;
the existing missing-price lookup leaves it in place. New e-book editions are
not automatically assigned zero by this one-time update.

The private audit is `metadata/ebook-msrp-zero-20261208.json` under the folder
opened by **Settings → Open profile folder**. It records each edition's previous
MSRP and classification evidence. Verified backups before and after this update
are in the sibling `backups` folder with prefixes `pre-ebook-msrp-zero` and
`ebook-msrp-zero-completed`.

## Owned unread backlog

**Shame stats** at the top counts owned unread works, remaining pages, recorded
spending and estimated reading hours. Switch between **All owned formats** and
**Physical copies only** and adjust **Reading speed**; both save immediately.
The estimate uses 250 words per page, not extracted text. See
[scope, progress and missing-data rules](SHAME-STATS.md).

Lifetime words read and estimated completed-book stack height remain planned.
Bibliography citation counts live in **Bibliographies → Connections & citation
stats → Repeatedly cited works**, described in the
[bibliography guide](BIBLIOGRAPHIES.md#statistics-for-repeatedly-cited-works).
