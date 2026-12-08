using System.Text.RegularExpressions;

namespace Scrinium.Core;

public sealed record FormatCount(string Label, int Count);

public sealed class BookFormatStatistics
{
    public IReadOnlyList<FormatCount> ReadTitles { get; }
    public IReadOnlyList<FormatCount> LibraryCopies { get; }

    public BookFormatStatistics(IEnumerable<Book> books)
    {
        var library = books.Where(book => !book.Excluded).DistinctBy(book => book.Id).ToArray();
        var read = new List<string>();
        var owned = new List<string>();
        foreach (var book in library)
        {
            var formats = ReadingRules.CompletedReadings(book)
                .Select(reading => RecordedFormat(book, book.Editions.Single(edition => edition.Id == reading.EditionId)))
                .Distinct().ToArray();
            if (formats.Length > 0)
                read.Add(formats.Contains("Unknown / ambiguous") ? "Unknown / ambiguous" : formats.Length == 1 ? formats[0]
                    : formats.Length == 2 && formats.Contains("Physical") && formats.Contains("E-book")
                        ? "Physical and e-book" : "Multiple formats");

            foreach (var edition in book.Editions)
            {
                var physical = edition.PhysicalCopies.Count > 0
                    ? edition.PhysicalCopies.Count(copy => !copy.Sold && !copy.IsLibraryLoan)
                    : !edition.IsLibraryLoan && edition.Holdings.Contains("Physical") ? 1 : 0;
                owned.AddRange(Enumerable.Repeat("Physical", physical));
                if (edition.Holdings.Contains("Ebook")) owned.Add("E-book");
                if (edition.Holdings.Contains("Audiobook")) owned.Add("Audiobook");
                if (edition.Holdings.Any(holding => holding is not ("Physical" or "Ebook" or "Audiobook"))) owned.Add("Other / unknown");
            }
        }
        ReadTitles = Counts(read);
        LibraryCopies = Counts(owned);
    }

    private static IReadOnlyList<FormatCount> Counts(IEnumerable<string> formats) => formats.GroupBy(value => value)
        .Select(group => new FormatCount(group.Key, group.Count()))
        .OrderBy(group => Order(group.Label)).ToArray();

    private static int Order(string label) => label switch
    {
        "Physical" => 0, "E-book" => 1, "Physical and e-book" => 2, "Audiobook" => 3,
        "Multiple formats" => 4, _ => 5
    };

    private static string RecordedFormat(Book book, Edition edition)
    {
        var evidence = new HashSet<string>();
        if (book.Calibre?.EditionId == edition.Id) evidence.Add("E-book");
        AddText(edition.Label);
        // Calibre editions often retain a print ISBN/binding in imported metadata.
        // The linked file identifies that saved edition as digital.
        if (book.Calibre?.EditionId != edition.Id && book.Goodreads?.EditionId == edition.Id)
            AddText(book.Goodreads.Fields.GetValueOrDefault("Binding", ""));
        if (edition.Holdings.Contains("Physical") || edition.PhysicalCopies.Count > 0) evidence.Add("Physical");
        if (edition.Holdings.Contains("Ebook")) evidence.Add("E-book");
        if (edition.Holdings.Contains("Audiobook")) evidence.Add("Audiobook");
        if (evidence.Count == 0 && edition.IsLibraryLoan) evidence.Add("Physical");
        return evidence.Count == 1 ? evidence.Single() : "Unknown / ambiguous";

        void AddText(string value)
        {
            if (Regex.IsMatch(value, @"\b(?:e-?book|kindle|epub|nook|digital)\b", RegexOptions.IgnoreCase)) evidence.Add("E-book");
            if (Regex.IsMatch(value, @"\b(?:physical|print|paperback|hardback|hardcover|leather(?:soft|touch)?|trutone|spiral|board book|library binding|plastic comb|sheet music)\b", RegexOptions.IgnoreCase)) evidence.Add("Physical");
            if (Regex.IsMatch(value, @"\b(?:audio(?:book)?|mp3|cassette)\b", RegexOptions.IgnoreCase)) evidence.Add("Audiobook");
        }
    }
}
