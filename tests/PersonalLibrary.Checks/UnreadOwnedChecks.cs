using System.Text.Json;
using PersonalLibrary.Core;
using PersonalLibrary.Infrastructure;

internal static class UnreadOwnedChecks
{
    public static void Run(string workspace, Action<bool, string> check, Action<Action, string> reject)
    {
        Book Physical(string name, int? pages = 240)
        {
            var b = new Book { Title = name }; b.SelectedEditionId = b.SelectedEdition.Id;
            b.SelectedEdition.PageCount = pages; b.SelectedEdition.Holdings.Add("Physical"); return b;
        }
        var unread = Physical("Synthetic unread"); unread.SelectedEdition.PurchasePrice = 10; unread.SelectedEdition.Msrp = 20;
        var duplicateCopy = Physical("Synthetic two copies"); duplicateCopy.SelectedEdition.PhysicalCopies = [new() { PurchasePrice = 5 }, new() { PurchasePrice = 7 }, new() { Sold = true, PurchasePrice = 90 }, new() { IsLibraryLoan = true }];
        var gift = Physical("Synthetic gift"); gift.SelectedEdition.IsGift = true; gift.SelectedEdition.PurchasePrice = 15; gift.SelectedEdition.Msrp = 25;
        var digital = new Book { Title = "Synthetic digital", Status = ReadingStatus.Unclassified }; digital.SelectedEditionId = digital.SelectedEdition.Id; digital.SelectedEdition.Holdings.Add("Ebook"); digital.SelectedEdition.PageCount = 100; digital.SelectedEdition.PurchasePrice = 3;
        var read = Physical("Synthetic completed"); ReadingRules.Classify(read, ReadingStatus.Read); ReadingRules.Start(read, null);
        var reference = Physical("Synthetic reference"); reference.Status = ReadingStatus.ReferenceOnly;
        var music = Physical("Synthetic music"); music.Status = ReadingStatus.MusicBook;
        var art = Physical("Synthetic art"); art.Status = ReadingStatus.PhotographyArtBook;
        var excluded = Physical("Synthetic excluded"); excluded.Excluded = true;
        var sold = Physical("Synthetic sold"); sold.SelectedEdition.PhysicalCopies = [new() { Sold = true, PurchasePrice = 100 }];
        var loan = Physical("Synthetic loan"); loan.SelectedEdition.IsLibraryLoan = true;
        var unowned = new Book { Title = "Synthetic wish" };
        Book[] library = [unread, duplicateCopy, gift, digital, read, reference, music, art, excluded, sold, loan, unowned];
        var before = JsonSerializer.Serialize(library, LibraryStore.Json);
        var stats = new UnreadOwnedStatistics(library);
        check(stats.Books.Count == 4 && stats.KnownRemainingPages == 820 && stats.Purchases.Spending.Amount == 25,
            "Unread-owned stats count unique works while cost counts held copies and digital purchases, omitting gifts, sold copies and loans");
        check(stats.Purchases.RetailValue.Amount == 45 && !stats.Books.Any(row => row.Book.Id == read.Id),
            "Unread backlog excludes completed rereads, reference/music/art and excluded works while preserving gift MSRP separately");
        var physical = new UnreadOwnedStatistics(library, physicalOnly: true);
        check(physical.Books.Count == 3 && physical.KnownRemainingPages == 720 && physical.Purchases.Spending.Amount == 22,
            "Physical-only backlog filters both effort and spending consistently");
        check(new UnreadOwnedStatistics([unread, unread]).Books.Count == 1 && JsonSerializer.Serialize(library, LibraryStore.Json) == before,
            "Backlog snapshots deduplicate work IDs without mutating original ownership or purchases");

        var progress = Physical("Synthetic partial", 400);
        ReadingRules.Start(progress, null); ReadingRules.Progress(progress, 100, ProgressUnit.Page);
        var shorter = new Edition { PageCount = 200, Holdings = ["Physical"] }; progress.Editions.Add(shorter); progress.SelectedEditionId = shorter.Id;
        var remaining = new UnreadOwnedStatistics([progress]);
        check(remaining.KnownRemainingPages == 150,
            "Page progress uses its reading edition fraction when the selected owned edition has a different length");
        ReadingRules.Progress(progress, 50, ProgressUnit.Percent); ReadingRules.Finish(progress, null, ReadingOutcome.PartiallyRead);
        check(new UnreadOwnedStatistics([progress]).KnownRemainingPages == 100,
            "Latest recorded percentage on a partial reading reduces remaining owned pages");
        ReadingRules.Classify(progress, ReadingStatus.ToRead);
        check(new UnreadOwnedStatistics([progress]).KnownRemainingPages == 200,
            "Returning a paused book to To read treats it as a fresh full-length plan");
        var dnf = Physical("Synthetic DNF", 100); ReadingRules.Start(dnf, null); ReadingRules.Progress(dnf, 25, ProgressUnit.Page); ReadingRules.Finish(dnf, null, ReadingOutcome.DidNotFinish);
        check(new UnreadOwnedStatistics([dnf]).KnownRemainingPages == 75,
            "Never-completed DNF books remain unfinished with their last progress subtracted");
        var fallback = Physical("Synthetic missing selected pages", null); fallback.Editions.Add(new Edition { PageCount = 320, Holdings = ["Ebook"] });
        check(new UnreadOwnedStatistics([fallback]).KnownRemainingPages == 320 && new UnreadOwnedStatistics([fallback]).AlternateOwnedEditions == 1 &&
            new UnreadOwnedStatistics([fallback], physicalOnly: true).MissingPageCounts == 1,
            "Page fallback uses another owned edition in scope and discloses it; it never borrows an unowned or out-of-scope page count");
        var unknown = Physical("Synthetic unknown", null); unknown.Editions.Add(new Edition { PageCount = 500 });
        check(new UnreadOwnedStatistics([unknown]).EstimatedHours(238) == null && new UnreadOwnedStatistics([unknown]).MissingPageCounts == 1,
            "All-missing page data stays unknown instead of inventing zero reading hours");
        ReadingRules.Start(unknown, null); ReadingRules.Progress(unknown, 30, ProgressUnit.Page);
        unknown.Editions.Add(new Edition { PageCount = 200, Holdings = ["Ebook"] });
        check(new UnreadOwnedStatistics([unknown]).KnownRemainingPages == 200 && new UnreadOwnedStatistics([unknown]).UnusableProgressCount == 1,
            "Progress with an unknown source edition length cannot silently be applied to another edition");
        ReadingRules.Progress(unknown, 25, ProgressUnit.Percent);
        check(new UnreadOwnedStatistics([unknown]).KnownRemainingPages == 150,
            "Percentage progress remains usable when the source edition length is missing");
        ReadingRules.Progress(unknown, 100, ProgressUnit.Percent);
        check(new UnreadOwnedStatistics([unknown]).KnownRemainingPages == 0 && new UnreadOwnedStatistics([unknown]).Books.Count == 1,
            "100-percent progress does not silently create a completed reading");

        var foreign = Physical("Synthetic foreign"); foreign.SelectedEdition.PurchasePrice = 10; foreign.SelectedEdition.PaidCurrency = PurchaseCurrency.USD;
        check(new UnreadOwnedStatistics([foreign]).Purchases.Spending.AwaitingConversion == 1 &&
            new UnreadOwnedStatistics([foreign], rates: new(new DateOnly(2026, 1, 1), 1.4m, .01m, 1.5m)).Purchases.Spending.Amount == 14,
            "Unread spending discloses unavailable foreign conversions and uses supplied dated rates");
        var both = Physical("Synthetic physical and digital"); both.SelectedEdition.Holdings.Add("Ebook"); both.SelectedEdition.PhysicalCopies.Add(new() { PurchasePrice = 8 }); both.SelectedEdition.PurchasePrice = 3;
        check(new UnreadOwnedStatistics([both]).Purchases.Spending.Amount == 11 && new UnreadOwnedStatistics([both], true).Purchases.Spending.Amount == 8,
            "Physical-only spending excludes a digital purchase on an edition with both formats");
        var speed = new UnreadOwnedStatistics([unread]);
        check(speed.EstimatedHours(119) == speed.EstimatedHours(238) * 2 && speed.EstimatedHours(476) == speed.EstimatedHours(238) / 2 &&
            speed.EstimatedHours(250) == 4,
            "Reading hours use the stated 250 words-per-page estimate and scale inversely with reading speed");
        check(new UnreadOwnedStatistics([]).EstimatedHours(238) == 0 && new UnreadOwnedStatistics([]).KnownRemainingPages == 0,
            "Empty owned backlog reports zero effort");
        reject(() => speed.EstimatedHours(0), "Zero reading speed rejected");
        reject(() => speed.EstimatedHours(601), "Out-of-range reading speed rejected");
        using var store = new LibraryStore(Path.Combine(workspace, "backlog-preferences"));
        store.SetSetting("shame-statistics", JsonSerializer.Serialize(new BacklogPreferences(119, true)));
        var saved = JsonSerializer.Deserialize<BacklogPreferences>(store.Setting("shame-statistics", "{}"))!.Validated();
        check(saved == new BacklogPreferences(119, true) && new BacklogPreferences().WordsPerMinute == 238 && new BacklogPreferences(900).Validated().WordsPerMinute == 600,
            "Backlog speed/scope settings round-trip and use a bounded 238-wpm default");
    }
}
