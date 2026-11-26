# Add books from shelf photos

The current importer is experimental. Evaluation of actual shelf photos on
November 26, 2026 found that whole-photo recognition missed most titles, including
readable decorated and light-on-dark spines. Disabling the page-oriented contrast
processing and cropping improved a few results but did not produce a usable
automatic inventory. Four orientation tabs do not reliably identify individual
books. This limitation is still unresolved; the one-time reviewed import described
below does not change the app's OCR behavior.

Select **Import shelf photos…** beside **+ Add a book** at the top of the app.
Choose one or more JPG, PNG, BMP, or TIFF photos. Scanning starts immediately
and runs offline with your installed Windows OCR language.

Each photo is read at 0°, 90°, 180°, and 270° after camera orientation correction.
Each orientation gets an editable text tab. Switch tabs to find readable text
from spines facing different directions. Scanning can take several seconds per
orientation. **Cancel scan** keeps completed results; choosing more photos appends
results. Individual failures appear in the status message.

1. Select a book's title in a result and choose **Selection → title**.
2. Select its author and choose **Selection → author**, or type either field.
   Correct spelling and join words split across lines. The author is optional.
3. Choose **Find / add this book…**, then **Search locally** to look for an
   existing book or an installed offline catalog match. **Search Open Library**
   is optional and sends your entered search to that service.
4. Open the existing book when found. Otherwise select a metadata result and
   **Use this book**, or choose **Enter manually…** for an offline entry.
5. Review the book editor and save. New entries start with **Physical** selected
   in **Book & editions**; change ownership and reading status as needed.
   Existing entries keep their saved ownership and reading history.
6. Return to the importer and repeat for the next book. Closing returns to a
   refreshed library view. Previously saved books remain saved.

Scanning alone never adds books. OCR cannot reliably separate titles, authors,
publisher logos, and neighboring spines, so this first version requires you to
identify and save each book. Local search helps avoid duplicates; it does not
prevent deliberately creating another entry through manual entry. Clear, straight,
well-lit close-ups of a few spines work best. Crop crowded or very wide photos
before selecting them. Hidden text, glare, blur, and decorative type may need
manual entry. Recognition is limited to the installed Windows OCR language.

The result tabs and unsaved title/author fields last only while this window is
open. Original photos are read without modification and are not copied into the
profile. Save the photos separately if you want to keep them. Temporary prepared
images are removed after scanning when possible. Saved books use the ordinary
book storage, history, and backup workflow; no OCR model is downloaded.

## Reviewing the November 26 shelf inventory

The authorized one-time AI-assisted import added 68 new works and recorded a
separate physical edition for 28 existing works. Four other works were already
marked physical. All 100 identified works have the **Shelf photos 2026-11-26**
shelf. To inspect them:

1. Open **My Books** and choose **Refresh library** if it was already open.
2. Clear the search, choose **All** reading statuses and all to-read groups,
   and select **Shelf photos 2026-11-26** in the shelf menu.
3. Choose **Show all books** to see all 100 titles.
4. Open any new book to check its author and metadata and choose its reading
   status. New works start **Unclassified**, with physical ownership recorded.
   Existing reading status, history, ratings, reviews and notes were preserved.
5. Open **Book & editions** to inspect physical ownership and complete edition
   details. Following the ownership correction, all 100 inventory books default
   to a physical edition with an explicit owned **Physical copy 1** record.
   Newly observed editions still say **physical edition unverified**. Older ebook
   editions and the edition links in reading history remain available.

Titles and available authors were read visually from the photos. Some author
names remain partial or unknown. ISBNs, publication dates, prices, covers and
reading activity were not inferred. Overlapping photo content was deduplicated;
two visible copies of one title were represented as one work with one confirmed
owned copy; a second copy/edition remains unverified. Unreadable/mostly hidden
books and an identifiable graphic novel outside the project's scope were omitted.
The original photos are unchanged.

A complete verified profile backup was made before saving. Private per-title
inventory, matching decisions, source hashes, import results and verification
reports are retained in the ignored `.local/shelf-review/` workspace directory.
The profile also records an import marker and source-to-book audit mapping to
prevent an accidental repeated application. These private files are not in Git.
