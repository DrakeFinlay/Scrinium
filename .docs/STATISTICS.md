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

Foreign amounts use a dated Bank of Canada snapshot to estimate CAD totals.
When foreign amounts exist and no cache is available, opening this section
attempts a rate fetch. **Refresh exchange rates** requests a new snapshot;
offline use keeps the cached one. These are snapshot conversions, not historical
transaction-date conversions or resale valuations.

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
