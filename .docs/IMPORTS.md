# Import libraries and look up metadata

[App overview](../README.md) · [Profiles and backups](SETUP.md) · [My Books](LIBRARY-BROWSING.md)

Imports are deliberate operations from **Settings**. Review the preview before
applying; the app backs up the profile before saving. Reopening the same source
does not intentionally create duplicate records for unchanged source identities.
New manual books and bibliography attachments use separate workflows below.

## Calibre

1. In **Settings → Calibre library**, use **Choose folder…** to select the folder
   containing `metadata.db`.
2. Choose **Refresh / preview**. Inspect additions, updates, missing files and
   records absent from the source. Preview does not import them.
3. Choose **Apply import** to save. This also remembers the folder for later
   refreshes. New ordinary books start **Unclassified**; explicit manga/comics
   are skipped. Choose statuses yourself in My Books.
4. Open a saved book's **Calibre** tab to inspect source metadata and ebook links.
   **Open EPUB** uses Calibre's viewer when available, with the Windows file
   association as fallback. A moved book folder can be resolved by its saved UUID
   while the source catalog is accessible.

Refresh reads Calibre's catalog without changing it, matches library/book UUIDs,
copies covers locally and retains links to ebook files. Source tags are not
automatically converted to personal shelves. Locally changed fields, personal
writing, ownership and reading history are preserved by reconciliation; Goodreads
metadata takes priority where the same work is linked. Missing source records
are kept in Scrinium. Custom Calibre column mapping is not implemented.

Removal is separate. In **My Books → Bulk edit → Remove selected…**, **Scrinium
only** keeps Calibre files and suppresses reimport of those source records.
**Both Scrinium and Calibre** is available for selections from one Calibre library;
it sends the complete book folders/formats to Calibre's trash after review and
backup. Close Calibre before confirming that action.

## Goodreads

1. In **Settings → Goodreads import**, optionally choose **Use reading dates
   from Goodreads ZIP…** and select the account-data ZIP containing reading
   sessions. Choose it before the CSV. **Clear ZIP selection** removes this
   selection; it is not a permanent source connection.
2. Choose **Choose Goodreads CSV…** and select your library export.
3. Inspect the preview, especially **Review** rows. Choose **Match to this book**
   for the correct existing record or **Add as a separate book** for a distinct
   work. **Undo match decision** lets you revise a choice. Unresolved rows stay
   for review rather than being matched arbitrarily.
4. Choose **Back up and import**. Reopen My Books or use **Refresh library** to
   reload imported values. The last import summary remains in Settings.

Goodreads supplies reading status, rating, review and source-managed shelves.
Calibre links, ownership, saved covers, private notes, bibliography evidence and
separate local reading history remain. A different ISBN can retain another
edition of the same work. Local To-read rank/date corrections and reason grades
survive imports. Blank/zero source ratings do not erase existing stars.

The CSV alone may omit start dates and individual rereads. The optional ZIP can
recover sessions where titles identify records unambiguously; repeated titles
need a unique matching finish date, otherwise the session is skipped for review.
Read Count alone does not invent dated rereads. The `read-b4-goodreads` shelf maps
to undated completed history, retaining its source value. Explicit manga/comics
rows are skipped. A Japanese To-read shelf can map to To read without acquiring
a fabricated canonical shelf position.

For older imports, **Recover Goodreads ratings…** requests a CSV and ZIP,
previews uniquely matched missing ratings, and preserves existing stars.
**Recover saved Goodreads order and dates…** instead uses source fields already
in the profile; it fills only recoverable missing values after a verified backup.
See [positions and dates](LIBRARY-BROWSING.md#positions-dates-and-goodreads-recovery).

## Metadata, covers, and the offline catalog

**+ Add a book → Search locally** searches My Books and an installed reference
catalog. **Search Open Library** is optional online lookup by title, author or
ISBN. In a saved book, choose **Book & editions → Find metadata or a cover…**,
review the candidate edition and choose which metadata/cover to use. **Use cover
only** changes artwork without applying the candidate's other fields. Ordinary
editor changes still need **Save & close**. A local cover can also be selected
with **Choose cover image…**.

For a library-wide search, choose **My Books → Find covers and MSRP… → Search
library**. Review **Allow covers and estimated MSRP from other editions** before
searching; it is selected by default. **Stop search** retains completed results.
**Back up and save results** saves missing values with source links, matched
ISBNs and alternate/estimated labels. Existing values and books changed since
search are preserved. This scan is library-wide, not limited to selected rows.
Use **Refresh library** afterward. An individual Goodreads-cover search is
available inside the same window.

An offline catalog is optional. In **Settings → Offline Open Library catalog**,
open the data-dumps page, obtain Authors and Editions dumps, and choose **Install
from data dumps…**, selecting authors first and editions second. Installation
uses additional disk space and can be cancelled; failed replacement preserves
the old index. It does not add those books to My Books or download their covers.
**Preview ISBN matches… → Back up and apply matches** fills eligible missing
edition metadata only when ISBN, title and author agree. The full production-sized
dump has not been validated; it is not needed for normal tracking.

## Other sources

- [Shelf photos](SHELF-PHOTOS.md): experimental offline recognition, with a
  reviewed find/add/save action for each book; no automatic inventory import.
- [Bibliographies](BIBLIOGRAPHIES.md): paste references, import an EPUB or scan
  page images for a saved source book. This attaches evidence rather than
  automatically adding every cited work to My Books.

Assisted historical data cleanups and research exports described in the
implementation log do not add general-purpose import buttons to the app.
