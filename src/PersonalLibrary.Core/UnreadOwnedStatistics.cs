namespace PersonalLibrary.Core;

public sealed record BacklogPreferences(int WordsPerMinute = 238, bool PhysicalOnly = false)
{
    public const int DefaultSpeed = 238;
    public const int MinimumSpeed = 50;
    public const int MaximumSpeed = 600;
    public BacklogPreferences Validated() => this with { WordsPerMinute = Math.Clamp(WordsPerMinute, MinimumSpeed, MaximumSpeed) };
}

public sealed record UnreadOwnedBook(Book Book, Edition Edition, decimal? RemainingPages, bool UnusableProgress);

public sealed class UnreadOwnedStatistics
{
    public const int EstimatedWordsPerPage = 250;
    public IReadOnlyList<UnreadOwnedBook> Books { get; }
    public decimal KnownRemainingPages { get; }
    public int MissingPageCounts { get; }
    public int AlternateOwnedEditions { get; }
    public int UnusableProgressCount { get; }
    public PurchaseStatistics Purchases { get; }

    public UnreadOwnedStatistics(IEnumerable<Book> library, bool physicalOnly = false, CanadianExchangeRates? rates = null)
    {
        var rows = new List<UnreadOwnedBook>();
        var money = new List<Book>();
        foreach (var book in library.DistinctBy(book => book.Id).Where(book => !book.Excluded &&
            book.Status is not (ReadingStatus.Read or ReadingStatus.ReferenceOnly or ReadingStatus.MusicBook or ReadingStatus.PhotographyArtBook) &&
            !book.Readings.Any(reading => reading.Outcome == ReadingOutcome.Completed)))
        {
            var owned = book.Editions.Where(edition => OwnsPhysical(edition) || !physicalOnly && OwnsDigital(edition)).ToArray();
            if (owned.Length == 0) continue;
            var preferred = owned.FirstOrDefault(edition => edition.Id == book.SelectedEdition.Id) ?? owned[0];
            var edition = preferred.PageCount is > 0 ? preferred : owned.FirstOrDefault(edition => edition.PageCount is > 0) ?? preferred;
            var remaining = edition.PageCount is > 0 ? (decimal?)edition.PageCount : null;
            var unusable = false;
            if (book.Status is ReadingStatus.CurrentlyReading or ReadingStatus.PartiallyRead or ReadingStatus.DidNotFinish)
            {
                var reading = book.ActiveReading ?? book.Readings.LastOrDefault(reading =>
                    reading.Outcome is ReadingOutcome.PartiallyRead or ReadingOutcome.DidNotFinish);
                if (reading?.Progress.LastOrDefault() is { } progress)
                {
                    var sourcePages = book.Editions.FirstOrDefault(item => item.Id == reading.EditionId)?.PageCount;
                    decimal? fraction = progress.Unit == ProgressUnit.Percent ? progress.Value / 100m :
                        sourcePages is > 0 ? progress.Value / sourcePages.Value : null;
                    if (fraction.HasValue) remaining *= 1 - Math.Clamp(fraction.Value, 0, 1);
                    else unusable = true;
                }
            }
            rows.Add(new(book, edition, remaining, unusable));
            var costBook = LibraryCloneForCosts(book, owned, physicalOnly);
            money.Add(costBook);
        }
        Books = rows;
        KnownRemainingPages = rows.Sum(row => row.RemainingPages ?? 0);
        MissingPageCounts = rows.Count(row => row.RemainingPages == null);
        AlternateOwnedEditions = rows.Count(row => row.Edition.Id != row.Book.SelectedEdition.Id);
        UnusableProgressCount = rows.Count(row => row.UnusableProgress);
        Purchases = new PurchaseStatistics(money, rates, currentOnly: true);
    }

    public decimal? EstimatedHours(int wordsPerMinute)
    {
        if (wordsPerMinute < BacklogPreferences.MinimumSpeed || wordsPerMinute > BacklogPreferences.MaximumSpeed)
            throw new InvalidOperationException($"Choose {BacklogPreferences.MinimumSpeed}–{BacklogPreferences.MaximumSpeed} words per minute.");
        return Books.Count > 0 && MissingPageCounts == Books.Count ? null : KnownRemainingPages * EstimatedWordsPerPage / wordsPerMinute / 60;
    }

    public static bool OwnsPhysical(Edition edition) => edition.PhysicalCopies.Count > 0
        ? edition.PhysicalCopies.Any(copy => !copy.Sold && !copy.IsLibraryLoan)
        : !edition.IsLibraryLoan && edition.Holdings.Contains("Physical");

    private static bool OwnsDigital(Edition edition) => !edition.IsLibraryLoan &&
        edition.Holdings.Any(holding => holding is "Ebook" or "Audiobook");

    private static Book LibraryCloneForCosts(Book book, Edition[] owned, bool physicalOnly) => new()
    {
        Id = book.Id,
        Editions = owned.Select(edition => new Edition
        {
            Holdings = physicalOnly ? ["Physical"] : edition.Holdings.ToList(),
            PhysicalCopies = edition.PhysicalCopies.ToList(), IsLibraryLoan = edition.IsLibraryLoan,
            Msrp = edition.Msrp, MsrpCurrency = edition.MsrpCurrency, MsrpIsEstimated = edition.MsrpIsEstimated,
            PurchasePrice = edition.PurchasePrice, PaidCurrency = edition.PaidCurrency, IsGift = edition.IsGift,
            PurchasedFrom = edition.PurchasedFrom, PurchaseCondition = edition.PurchaseCondition
        }).ToList()
    };
}
