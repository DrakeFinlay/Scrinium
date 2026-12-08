using System.Text.Json;
using Scrinium.Core;
using Scrinium.Infrastructure;

internal static class FormatSpendingChecks
{
    public static void Run(Action<bool, string> check)
    {
        var print = Finished("Print reread", new Edition { Label = "Paperback" });
        print.Readings.Add(new Reading { EditionId = print.SelectedEdition.Id, Outcome = ReadingOutcome.Completed, ApproximateFinishYear = 2025 });
        print.Editions.Add(new Edition { Label = "Ebook", Holdings = ["Ebook"] });
        print.SelectedEditionId = print.Editions[1].Id;
        var digital = Finished("Linked ebook", new Edition { Label = "Calibre edition", Holdings = ["Ebook"] });
        digital.Calibre = new(Guid.NewGuid(), Guid.NewGuid(), "synthetic", digital.SelectedEdition.Id,
            new("Linked ebook", "Fictional author", "", "", null, "", "", null, "", [], [], [], null));
        digital.Goodreads = new("synthetic", new() { ["Binding"] = "Paperback" }, [], digital.SelectedEdition.Id, null);
        var both = Finished("Read in two formats", new Edition { Label = "Paperback" });
        var other = new Edition { Label = "Kindle edition" };
        both.Editions.Add(other);
        both.Readings.Add(new Reading { EditionId = other.Id, Outcome = ReadingOutcome.Completed });
        var shared = Finished("Shared edition", new Edition { Label = "Paperback", Holdings = ["Physical", "Ebook"] });
        var unknown = Finished("Unknown edition", new Edition());
        var audio = Finished("Audio reading", new Edition { Label = "Audiobook" });
        var loan = Finished("Borrowed print", new Edition { IsLibraryLoan = true });
        var reference = Finished("Reference only", new Edition { Holdings = ["Physical"] });
        reference.Status = ReadingStatus.ReferenceOnly;
        var music = Finished("Special collection", new Edition { Holdings = ["Physical"] });
        music.Status = ReadingStatus.MusicBook;
        var excluded = Finished("Excluded", new Edition { Label = "Paperback", Holdings = ["Physical"] });
        excluded.Excluded = true;
        var unfinished = new Book { Title = "Not finished", Status = ReadingStatus.DidNotFinish };
        unfinished.Readings.Add(new Reading { EditionId = unfinished.SelectedEdition.Id, Outcome = ReadingOutcome.DidNotFinish });
        Book[] readBooks = [print, digital, both, shared, unknown, audio, loan, reference, music, excluded, unfinished];
        var before = JsonSerializer.Serialize(readBooks, LibraryStore.Json);
        var formats = new BookFormatStatistics(readBooks);
        check(formats.ReadTitles.SequenceEqual([new FormatCount("Physical", 2), new("E-book", 1), new("Physical and e-book", 1), new("Audiobook", 1), new("Unknown / ambiguous", 2)]),
            "Read-format pie counts each finished title once, keeps mixed rereads and uncertain editions distinct, and includes undated/borrowed readings");
        check(formats.ReadTitles.Sum(item => item.Count) == 7,
            "Read-format pie excludes unfinished, reference-only, special and excluded titles without counting a reread twice");
        check(formats.ReadTitles.Single(item => item.Label == "E-book").Count == 1,
            "Read formats use the reading edition rather than selected edition, and a Calibre file takes precedence over retained print binding metadata");

        var copies = new Book { Title = "Several owned formats", Editions = [new Edition
        {
            Holdings = ["Physical", "Ebook", "Audiobook"], PhysicalCopies =
            [new(), new() { IsGift = true }, new() { Sold = true }, new() { IsLibraryLoan = true }]
        }] };
        var legacy = new Book { Title = "Legacy holdings", Editions = [new Edition { Holdings = ["Physical", "Ebook"] }] };
        var sold = new Book { Title = "Sold copy and retained ebook", Editions = [new Edition
        { Holdings = ["Physical", "Ebook"], PhysicalCopies = [new() { Sold = true }] }] };
        var unowned = new Book { Title = "Unowned catalog", Editions = [new Edition { Label = "Ebook" }] };
        var owned = new BookFormatStatistics([copies, legacy, sold, loan, reference, music, excluded, unowned]);
        check(owned.LibraryCopies.SequenceEqual([new FormatCount("Physical", 5), new("E-book", 3), new("Audiobook", 1)]),
            "Library-format pie counts every held physical copy and each owned digital edition once, including gifts and both formats");
        check(new BookFormatStatistics([sold, loan, unowned]).LibraryCopies.SequenceEqual([new FormatCount("E-book", 1)]),
            "Library-format pie excludes sold copies, loans, stale physical flags and unowned metadata without losing retained ebook ownership");
        check(new BookFormatStatistics([]).ReadTitles.Count == 0 && new BookFormatStatistics([]).LibraryCopies.Count == 0,
            "Empty libraries produce empty format distributions");
        check(before == JsonSerializer.Serialize(readBooks, LibraryStore.Json), "Format statistics do not mutate reading, edition or ownership metadata");

        var purchases = new Book { Title = "Synthetic purchase history", Editions = [new Edition
        {
            Msrp = 9999, Holdings = ["Physical"], PhysicalCopies =
            [
                new() { PurchasePrice = 10, PurchaseCondition = PurchaseCondition.New, PurchasedFrom = " Store   A " },
                new() { PurchasePrice = 8, PaidCurrency = PurchaseCurrency.USD, PurchaseCondition = PurchaseCondition.Used, PurchasedFrom = "store a" },
                new() { PurchaseCondition = PurchaseCondition.Used, PurchasedFrom = "STORE A" },
                new() { PurchasePrice = 5 },
                new() { PurchasePrice = 7, PurchaseCondition = PurchaseCondition.Used, PurchasedFrom = "Store A", Sold = true },
                new() { PurchasePrice = 999, PurchaseCondition = PurchaseCondition.New, PurchasedFrom = "Gift shop", IsGift = true },
                new() { PurchasePrice = 999, PurchaseCondition = PurchaseCondition.Used, PurchasedFrom = "Loan", IsLibraryLoan = true }
            ]
        }] };
        var free = new Book { Title = "Zero-price purchase", Editions = [new Edition
        { Holdings = ["Ebook"], PurchasePrice = 0, PaidCurrency = PurchaseCurrency.JPY, PurchasedFrom = "Free books", PurchaseCondition = PurchaseCondition.New }] };
        var foreign = new Book { Title = "Foreign purchase", Editions = [new Edition
        { PurchasePrice = 100, PaidCurrency = PurchaseCurrency.JPY, PurchasedFrom = "Overseas", PurchaseCondition = PurchaseCondition.Used }] };
        var omitted = new Book { Title = "Excluded purchase", Excluded = true, Editions = [new Edition { PurchasePrice = 1000, PurchasedFrom = "Omitted", PurchaseCondition = PurchaseCondition.New }] };
        Book[] purchaseBooks = [purchases, free, foreign, omitted];
        var original = JsonSerializer.Serialize(purchaseBooks, LibraryStore.Json);
        var rates = new CanadianExchangeRates(new DateOnly(2026, 11, 16), 1.25m, .01m, 1.5m);
        var lifetime = new PurchaseStatistics(purchaseBooks, rates);
        check(lifetime.SpendingOnNew == new PurchaseTotal(10, 2, 0, 0) && lifetime.SpendingOnUsed == new PurchaseTotal(18, 3, 1, 0) &&
            lifetime.SpendingWithUnknownCondition == new PurchaseTotal(5, 1, 0, 0) && lifetime.Spending.Amount == 33,
            "New/used spending uses actual price paid and CAD conversion, preserves zero/missing distinctions and reconciles unknown condition");
        check(lifetime.SpendingByVendor.Single(item => item.Label == "Store A").Total == new PurchaseTotal(27, 3, 1, 0) &&
            lifetime.SpendingByVendor.Single(item => item.Label == "Unknown purchase place").Total.Amount == 5 &&
            lifetime.SpendingByVendor.All(item => item.Label is not ("Gift shop" or "Loan" or "Omitted")),
            "Spending by place normalizes vendor names, retains unassigned spending, excludes gifts/loans/exclusions and never substitutes MSRP");
        var offline = new PurchaseStatistics(purchaseBooks);
        check(offline.SpendingOnUsed == new PurchaseTotal(7, 1, 1, 2) && offline.SpendingOnNew == new PurchaseTotal(10, 2, 0, 0),
            "Condition spending shows foreign amounts awaiting rates while counting recorded foreign zeros offline");
        check(offline.SpendingByVendor.Single(item => item.Label == "Overseas").Total == new PurchaseTotal(0, 0, 0, 1) &&
            offline.SpendingByVendor.Single(item => item.Label == "Free books").Total == new PurchaseTotal(0, 1, 0, 0),
            "Place spending distinguishes awaiting conversion from a genuine zero amount");
        var current = new PurchaseStatistics(purchaseBooks, rates, currentOnly: true);
        check(current.SpendingOnUsed == new PurchaseTotal(10, 1, 1, 0) && current.SpendingOnNew.Amount == 10 && current.Spending.Amount == 25 &&
            current.SpendingByVendor.Single(item => item.Label == "Store A").Total.Amount == 20,
            "Current spending groups exclude sold and unowned purchases while lifetime retains them");
        check(lifetime.SpendingByVendor.Sum(group => group.Total.Amount) == lifetime.Spending.Amount &&
            original == JsonSerializer.Serialize(purchaseBooks, LibraryStore.Json), "Spending groups reconcile recorded totals and never modify financial records");
    }

    private static Book Finished(string title, Edition edition)
    {
        var book = new Book { Title = title, Editions = [edition], SelectedEditionId = edition.Id, Status = ReadingStatus.Read };
        book.Readings.Add(new Reading { EditionId = edition.Id, Outcome = ReadingOutcome.Completed });
        return book;
    }
}
