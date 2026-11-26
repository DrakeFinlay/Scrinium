# Online bibliography discovery investigation

Investigated November 26, 2026. This records findings and a proposed implementation;
it does not describe a newly available app feature. No personal profile was changed.

## Finding

Title and author are sufficient to start discovery, but the app currently searches
only Internet Archive. It cannot perform the broader web research available in a
ChatGPT conversation. The principal gap is search and source retrieval, followed
by format and coverage handling; replacing a metadata API alone would not fix it.

There is **no existing AI integration in the executable**: inspection found no
model client, model/key configuration, or general web-search provider. The chat's
research tools are not capabilities of the WPF application.

## What the app actually does

| Stage | Current behavior | Missing capability |
| --- | --- | --- |
| Discovery | `PublicBibliographyLookup.SearchAsync`: Internet Archive advanced search, at most 20 editions. ISBN takes precedence; otherwise quoted title and all author words are required. Restricted items are excluded. | General search, title/author variants, edition verification and fallback searches. |
| Retrieval | Archive metadata followed by a public EPUB or `_djvu.txt`, up to 40 MB. Requests and redirects are restricted to HTTPS Internet Archive hosts. | Publisher/author/library HTML, linked bibliography pages, text PDFs and rendered previews. |
| Extraction | EPUB reader handles supported bibliography/notes layouts. Scan text looks for bibliography, works cited, references or further reading, then stops at later sections including notes. | Multi-page HTML indexes, online endnotes, multiple section manifests, explicit coverage assessment. |
| Interpretation | Existing citation processing preserves text and supports full/short references and contextual `Ibid.`. | Evidence-constrained optional model extraction for unfamiliar layouts. |
| Local matching | Normalized title/author matching, accents and supported edition branding; ambiguous matches remain unresolved. | Broader, evidenced alias/identifier normalization, including missing author attribution. |
| Provenance | Source hash, entry context, and one online source descriptor with URLs and retrieval time. | Multiple sources, page/section-level evidence, retrieval attempts and missing coverage. |
| Graph | Saved pasted, EPUB and online evidence feed citation interpretation and connections. | A discovery report feeding this existing path, rather than an independent set of manually created graph edges. |

Relevant code: [lookup](../src/PersonalLibrary.Infrastructure/PublicBibliographyLookup.cs),
[online UI](../src/PersonalLibrary.App/PublicBibliographyWindow.cs),
[source model](../src/PersonalLibrary.Core/EpubBibliography.cs).
Open Library and Google Books catalog enrichment are separate from this lookup;
catalog descriptions, page counts and ISBNs do not supply cited works.

## Live examples

Calling the current `SearchAsync` with title and author, with ISBN empty, produced:

| Query | Result on November 26 |
| --- | --- |
| Catechism of the Catholic Church / Catholic Church | One result: *Catechism of the Catholic Church: modifications from the editio typica.* This is not verification of the complete Catechism. |
| Rubicon / Tom Holland | Zero results. |

The read-only harness and JSON result remain ignored under
`.local/bibliography-discovery-audit/`. These results establish a discovery gap,
not a local matching failure or proof that online references are unavailable.

### Catechism

The [Vatican's text of paragraph 1014](https://www.vatican.va/archive/ENG0015/__P2I.HTM)
contains footnote 587 citing *The Imitation of Christ*, book 1, chapter 23,
section 1. That is directly retrievable primary citation evidence. The citation
does not print Thomas à Kempis as its author; supplying that attribution is a
separate work-identity step and must not be presented as text extracted there.

The [USCCB edition's Index of Citations](https://www.usccb.org/sites/default/files/flipbooks/catechism/743/)
also indexes this work under anonymous authors, with a pointer to paragraph 1014.
Search indexing exposed its text, but the page response retrieved in this audit
contained navigation rather than the complete page text. A search snippet alone
does not verify that the entire index has been extracted. See also the
[USCCB explanation of the indexes](https://www.usccb.org/committees/catechism/faq-about-catechism).

This needs a citation-index/notes adapter, rather than an assumption that every
book has a modern section headed Bibliography. Traversing the complete index and
referenced notes could support a larger extraction; this audit did not do that.

### Rubicon

The [publisher page](https://www.penguinrandomhouse.com/books/81818/rubicon-by-tom-holland/)
identifies the book and offers a sample. The
[Free Library catalog](https://catalog.freelibrary.org/Record/1608160) records a
bibliography on pages 392–399 for its edition. Neither retrieved page supplied
those references. Page ranges differ between editions and must stay edition-bound.

The [publisher's reading guide](https://www.penguinrandomhouse.com/books/81818/rubicon-by-tom-holland/readers-guide)
and [author's preface](https://www.tom-holland.org/tom-holland-posts/2015/09/02/rubicon-prefact/)
are accessible leads, not a verified complete bibliography. Other search results
included lists of works relevant to Rome and articles citing *Rubicon*. Those
are not evidence that Holland cited those works. Citation direction matters.

This investigation **did not verify a complete publicly retrievable Rubicon
bibliography**. That does not disprove the earlier ChatGPT result; its exact
source and evidence would be needed to establish completeness. A structured list
without that evidence cannot be accepted as verification.

## Search and AI options

One viable implementation is an OpenAI Responses API integration with its
[`web_search` tool](https://developers.openai.com/api/docs/guides/tools-web-search).
It can search and, with supported models, open/find pages. URL annotations and
`web_search_call.action.sources` expose source links. This could supply search
without a second search vendor. It would still be a new app integration needing
credentials, explicit online use, bounded spending and cancellation.

Alternatively, use a search-provider API plus an ordinary retrieval client, with
optional AI extraction. Keep those behind interfaces so the provider can change.
A text-only model request does not itself add web search. Structured extraction
can help, but [schema-conforming output can still contain mistakes](https://developers.openai.com/api/docs/guides/structured-outputs).

In either approach, retain independently retrieved supporting content: model
citations and a list of consulted URLs do not establish complete section coverage
or provide a durable copy of every evidence passage. No paid API call or new
provider configuration was added during this investigation.

## Proposed pipeline

1. **Identify the work.** Start with title and author; optional ISBN, language and
   edition constrain results without preventing title-only discovery. Keep search
   aliases separate from the user's saved title. Verify the candidate actually
   contains this work, rather than a supplement, review or similarly titled book.
2. **Search broadly, then narrow.** Try title/author variants with bibliography,
   references, endnotes and index of citations. Prefer actual editions and
   publisher/author pages; retain libraries and Archive as useful leads. Classify
   third-party transcriptions explicitly. Reject related-reading lists and works
   merely citing the target. Search snippets are leads, not verified entries.
3. **Retrieve accessible evidence.** Read HTML/plain text/EPUB first, followed by
   text PDF and rendered public previews where needed; image OCR can follow.
   Preserve the Archive downloader's existing restrictions. A separate general
   retriever needs public-address checks, redirect revalidation, content/size and
   time limits, cancellation and bounded page traversal. Do not bypass access
   controls. Treat source content as data, never as instructions to the app/model.
4. **Locate and account for sections.** Track bibliography, reference, endnote and
   citation-index sections across pages. Record inspected pages, expected scope,
   missing pages, unreadable blocks and truncation. Catalog metadata can identify
   where to look; it cannot supply missing reference text.
5. **Extract only evidenced references.** Reuse deterministic parsers first.
   Optional model extraction receives retrieved blocks and returns raw reference
   text plus source offsets/locators. Verify supporting spans against retained
   text before accepting an extraction. A title guessed from a subject or model
   memory must not become a reference. Preserve unparsed notes for review.
6. **Normalize and match.** Preserve raw names/titles alongside normalized values.
   Normalize accents, initials, punctuation and supported edition variants;
   additional aliases/attributions need their own evidence or an explicit
   inference marker. Reuse local matching. Consolidate repeated occurrences while
   retaining every source locator; do not collapse volumes or distinct works.
   One clear local match links the reference, multiple candidates stay ambiguous,
   and no match remains external. This does not merge library records or import
   every cited title as an owned book.
7. **Preview and save through the existing pipeline.** Show source URLs, coverage,
   reference evidence and local matches. Explicit save persists the report and
   feeds existing citation processing/graph refresh. Keep earlier good evidence
   when discovery fails; do not silently replace a complete result with partial
   results. Version sources and reject stale previews.

## Coverage and evidence are separate

| Display state | Meaning |
| --- | --- |
| Complete | Every part of the declared reference scope for an identified edition was retrieved and accounted for, with no known missing/truncated/unreadable portions. State the scope, such as bibliography section, rather than implying all citations in the book. |
| Partial | Some references have direct evidence, but source coverage is incomplete or uncertain. Include missing sections/pages and reasons. |
| Inferred | A work identity or attribution was interpreted from supporting evidence rather than printed explicitly. Show this per reference independently of Complete/Partial coverage. Unsubstantiated guesses are excluded. |
| Unavailable | Bounded discovery found no accessible usable reference material. This does not mean the book contains no citations. |

Keep Not searched, Cancelled and Failed distinct from Unavailable. A network error
must not be recorded as an authoritative negative result. A fully downloaded
section can still contain unresolved references; show interpretation and matching
counts separately from retrieval coverage. Third-party evidence needs a visible
source-kind label even if its own section was fully retrieved.

## Suggested implementation boundaries

- `IBibliographySearch`: returns candidate URLs, query provenance and candidate
  source kind. It neither invents references nor writes the personal database.
- `IBibliographySourceRetriever`: returns final URL, access result, retrieval
  time, content type, retained content/hash and page/section locators.
- `IReferenceExtractor`: returns raw text, exact supporting spans and interpreted
  fields with method/version; AI-backed and deterministic implementations share
  the same evidence contract.
- `BibliographyDiscoveryReport`: work/edition identity, multiple sources and
  attempts, declared scope, coverage/reasons, missing sections, extracted entries,
  interpretation evidence and ambiguous local match candidates. Keep search and
  retrieval errors, parser/model versions and any API usage separately.
- Persistence/UI: extend the current single-source descriptor rather than
  encoding multiple URLs into citation prose. Retained source material belongs
  with personal evidence and backups, not a replaceable catalog cache.

## Recommended delivery order and acceptance checks

1. Add search, bounded HTML retrieval, an evidence report and preview/save through
   existing connections. Use stored synthetic publisher/index fixtures. Test that
   CCC-style title-only citations remain extracted even when author is absent;
   attributed author matching is separately evidenced or marked inferred.
2. Add multi-page index/notes traversal and supported PDF/preview extraction.
   Exercise missing pages, differing editions, redirects, rate limits, cancelled
   requests, unreadable content and repeated references with multiple locators.
3. Add optional evidence-constrained model extraction/normalization for formats
   deterministic readers cannot handle. Configure provider and budgets explicitly;
   benchmark against the deterministic path before relying on it.

At each stage, reject metadata-only results, related-book recommendations,
reverse-direction citations, fabricated model entries and search-snippet-only
claims of complete coverage. Test that partial/inferred results remain labeled,
ambiguous local books remain unresolved, failed refreshes preserve saved evidence,
and saving then reopening produces the same connections offline. A Rubicon test
must use an actually retained source fixture; expected references cannot be
constructed from a model's knowledge of Roman history.

For the current app, use pasted references or local EPUB/photo import as described
in [Bibliographies](BIBLIOGRAPHIES.md). Online discovery remains Archive-only.
There is no new Discover Online button or API setup screen in this change.
