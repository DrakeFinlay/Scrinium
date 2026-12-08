using Scrinium.Core;

internal static class ToReadRecommendationChecks
{
    public static void Run(Action<bool, string> check)
    {
        static bool Near(double a, double b) => Math.Abs(a - b) < 0.00000001;
        var evidence = Enumerable.Range(1, 3).Select(i => new Book
        {
            Title = $"Fictional liked history {i}", Author = $"Finished writer {i}",
            Status = ReadingStatus.Read, Rating = 5, Shelves = ["shared topic"]
        }).ToArray();
        Book Candidate(string title, int? interest = null, int? obligation = null, int? canon = null) => new()
        {
            Title = title, Author = title + " writer", Shelves = ["shared topic"],
            PersonalInterest = interest, ReadingObligation = obligation, WiderCanon = canon
        };
        Recommendation Match(Book book) => Recommendations.Rank([.. evidence, book]).Matches.Single();
        var unrated = Candidate("Unrated");
        var baseline = Match(unrated);
        check(Near(baseline.Score, 1.2) && baseline.ToReadAdjustment == 0,
            "Blank To-read reasons retain the exact existing author/topic score");
        var neutral = Match(Candidate("Neutral", 3, 3, 3));
        check(neutral.Score == baseline.Score && neutral.ToReadAdjustment == 0,
            "Three-star To-read grades are neutral rather than an automatic reward or penalty");
        var interest = Candidate("Interest", interest: 5);
        var obligation = Candidate("Obligation", obligation: 5);
        var canon = Candidate("Canon", canon: 5);
        var hierarchy = Recommendations.Rank([.. evidence, canon, obligation, interest]).Matches;
        check(hierarchy.Select(pick => pick.Book.Id).SequenceEqual([interest.Id, obligation.Id, canon.Id]) &&
            Near(hierarchy[0].ToReadAdjustment, 1) && Near(hierarchy[1].ToReadAdjustment, 2d / 3) &&
            Near(hierarchy[2].ToReadAdjustment, 1d / 3),
            "Equal five-star grades boost interest then obligation then canon with weights 3:2:1 even when other grades are blank");
        var allFive = Candidate("All five", 5, 5, 5);
        var partial = Candidate("Partial average 3.5", 5, 2);
        var full = Recommendations.Rank([.. evidence, partial, interest, allFive]).Matches;
        check(full.Select(pick => pick.Book.Id).SequenceEqual([allFive.Id, interest.Id, partial.Id]) &&
            Near(full[0].ToReadAdjustment, 2) && Near(full[2].ToReadAdjustment, 2d / 3),
            "Five stars across the board beats an interest-five book with a 3.5 filled-grade average on equal history evidence");
        check(Match(Candidate("Interest and neutral", 5, 3, 3)).Score == Match(interest).Score &&
            Match(Candidate("Canon and neutral", 3, 3, 5)).Score == Match(canon).Score,
            "Adding neutral grades leaves a partial rating's score unchanged; missing criteria never become zero-star penalties");
        var low = Match(Candidate("Low interest", 1));
        check(Near(low.Score, .2) && Near(low.ToReadAdjustment, -1) &&
            low.Reasons.SequenceEqual(baseline.Reasons),
            "Low To-read grades lower the current score while preserving its separate finished-book evidence");
        check(Recommendations.Rank([.. evidence, Candidate("All low", 1, 1, 1)]).Matches.Count == 0,
            "A nonpositive adjusted recommendation is omitted under the existing positive-match rule");
        var unmatched = new Book { Title = "No matching history", PersonalInterest = 5, ReadingObligation = 5, WiderCanon = 5 };
        check(Recommendations.Rank([.. evidence, unmatched]).Matches.Count == 0 &&
            Recommendations.Rank([allFive]).Matches.Count == 0,
            "To-read grades boost existing positive matches and cannot replace missing reading-history evidence");
        var negativeEvidence = new Book { Title = "Disliked history", Rating = 1, Status = ReadingStatus.Read, Shelves = ["shared topic"] };
        check(Recommendations.Rank([negativeEvidence, allFive]).Matches.Count == 0,
            "Maximum To-read grades cannot turn a nonpositive history match into a recommendation");
        var strong = Candidate("Strong history");
        var weak = Candidate("Weak history", canon: 5); weak.Shelves = []; weak.Author = evidence[0].Author;
        var blended = Recommendations.Rank([.. evidence, weak, strong]).Matches;
        check(blended[0].Book.Id == strong.Id && Near(blended[1].Score, .4 + 1d / 3),
            "A stronger existing history match can outrank a grade-boosted weak match because grades add to rather than replace the algorithm");
        allFive.SelectedEdition.Holdings = ["Physical"];
        check(Recommendations.Rank([.. evidence, allFive], ownedOnly: true).Matches.Single().Score == Match(allFive).Score,
            "Physical To-read recommendations use the same weighted adjustment as the main To-read section");
        var sameAuthorLow = Candidate("A low priority same author");
        var sameAuthorHigh = Candidate("Z high priority same author", 5, 5, 5); sameAuthorHigh.Author = sameAuthorLow.Author;
        var overview = Recommendations.Overview([.. evidence, sameAuthorLow, sameAuthorHigh]);
        check(overview.ToRead.Single().Book.Id == sameAuthorHigh.Id,
            "Weighted ranking precedes the existing one-book-per-author overview selection");
        var now = new DateTimeOffset(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);
        var snoozed = Candidate("Snoozed", 5, 5, 5); Recommendations.Snooze(snoozed, now);
        var dismissed = Candidate("Dismissed", 5, 5, 5); dismissed.RecommendationDismissed = true;
        var excluded = Candidate("Excluded", 5, 5, 5); excluded.Excluded = true;
        var completed = Candidate("Completed reread queue", 5, 5, 5);
        ReadingRules.Start(completed, null); ReadingRules.Finish(completed, null, ReadingOutcome.Completed);
        ReadingRules.Classify(completed, ReadingStatus.ToRead);
        var other = Candidate("Outside To read", 5, 5, 5); other.Status = ReadingStatus.Unclassified;
        check(Recommendations.Rank([.. evidence, snoozed, dismissed, excluded, completed, other], asOf: now).Matches.Count == 0,
            "Maximum priority grades cannot override snoozes, dismissals, exclusions, completed history or non-To-read status");
        var before = baseline.Score;
        evidence[0].PersonalInterest = 1; evidence[0].ReadingObligation = 5; evidence[0].WiderCanon = 4;
        check(Match(unrated).Score == before && unrated.Rating == null && unrated.Readings.Count == 0 &&
            interest.PersonalInterest == 5 && interest.ReadingObligation == null,
            "Reason grades on completed evidence do not train taste or mutate saved overall ratings and reading data");
    }
}
