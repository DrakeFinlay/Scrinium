using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;
using Scrinium.Core;
using Scrinium.Infrastructure;

internal static class ToReadReasonChecks
{
    public static void Run(string workspace, Action<bool, string> check, Action<Action, string> reject)
    {
        using (var immediate = new LibraryStore(Path.Combine(workspace, "immediate-reasons")))
        {
            var original = new Book { Title = "Fictional immediate rating", Notes = "Saved note", PersonalInterest = 2 };
            immediate.Save(original);
            var draft = LibraryStore.Clone(original); draft.Title = ""; draft.Notes = "Unsaved draft";
            var latest = immediate.FindBook(original.Id)!; latest.Author = "New saved author"; immediate.Save(latest);
            using (var connection = new SqliteConnection($"Data Source={Path.Combine(immediate.Profile, "personal.sqlite")};Pooling=False"))
            {
                connection.Open(); using var command = connection.CreateCommand();
                command.CommandText = "UPDATE books SET document=json_set(document,'$.FutureMetadata','Keep this unknown field')";
                command.ExecuteNonQuery();
            }
            var rated = immediate.SaveToReadReason(draft.Id, ToReadReason.WiderCanon, 4);
            check(rated.Title == original.Title && rated.Notes == "Saved note" && rated.Author == "New saved author" &&
                rated.PersonalInterest == 2 && rated.WiderCanon == 4 && draft.Notes == "Unsaved draft",
                "Immediate star save uses current stored metadata and leaves unrelated invalid editor drafts untouched");
            var change = immediate.Changes(original.Id)[0];
            check(JsonNode.Parse(change.After!)!["FutureMetadata"]!.GetValue<string>() == "Keep this unknown field",
                "Immediate star saves preserve unmapped raw stored metadata");
            check(LibraryStore.ChangeFields(change).Single().Field == "WiderCanon",
                "Clicking a reason star records only that reason in change history");
            var count = immediate.Changes(original.Id).Count;
            immediate.SaveToReadReason(original.Id, ToReadReason.WiderCanon, 4);
            check(immediate.Changes(original.Id).Count == count, "Clicking the same star twice creates no duplicate save event");
            immediate.SaveToReadReason(original.Id, ToReadReason.PersonalInterest, 5);
            immediate.SaveToReadReason(original.Id, ToReadReason.ReadingObligation, 1);
            var cleared = immediate.SaveToReadReason(original.Id, ToReadReason.WiderCanon, null);
            check(cleared.PersonalInterest == 5 && cleared.ReadingObligation == 1 && cleared.WiderCanon == null &&
                immediate.FindBook(original.Id)!.WiderCanon == null,
                "Immediate independent star and clear actions persist without a full editor save");
            reject(() => immediate.SaveToReadReason(original.Id, ToReadReason.PersonalInterest, 6), "Immediate save rejects invalid stars");
            reject(() => immediate.SaveToReadReason(original.Id, (ToReadReason)99, 3), "Immediate save rejects an unknown reason");
            reject(() => immediate.SaveToReadReason(Guid.NewGuid(), ToReadReason.WiderCanon, 3), "Immediate save cannot invent a missing book");
        }
        var root = Path.Combine(workspace, "to-read-reasons");
        var book = new Book { Title = "Fictional reading choice", PersonalInterest = 5, ReadingObligation = 1, WiderCanon = 3 };
        using (var store = new LibraryStore(root))
        {
            store.Save(book);
            var saved = store.FindBook(book.Id)!;
            check(saved.PersonalInterest == 5 && saved.ReadingObligation == 1 && saved.WiderCanon == 3 && saved.Rating == null,
                "Three independent To-read reasons persist without inventing an overall book rating");
            foreach (var invalid in new[] { 0, -1, 6 })
            {
                foreach (var field in new[] { nameof(Book.PersonalInterest), nameof(Book.ReadingObligation), nameof(Book.WiderCanon) })
                {
                    var candidate = LibraryStore.Clone(saved);
                    typeof(Book).GetProperty(field)!.SetValue(candidate, invalid);
                    reject(() => store.Save(candidate), $"{field} rejects {invalid} stars");
                }
            }
            check(store.Changes(book.Id).Count == 1 && store.FindBook(book.Id)!.PersonalInterest == 5,
                "Rejected reason ratings leave saved data and change history untouched");
            saved.ReadingObligation = null; store.Save(saved);
            var changes = LibraryStore.ChangeFields(store.Changes(book.Id)[0]);
            check(store.FindBook(book.Id)!.ReadingObligation == null && changes.Any(field => field.Field == "ReadingObligation" && field.Before == "1" && field.After == "(not recorded)"),
                "Clearing a reason saves unrated and records its before/after value");
            ReadingRules.Start(saved, null); ReadingRules.Finish(saved, null, ReadingOutcome.Completed); store.Save(saved);
            saved = store.FindBook(book.Id)!;
            check(saved.PersonalInterest == 5 && saved.WiderCanon == 3 && saved.ReadingObligation == null,
                "Starting and finishing a book preserves its To-read reasons");
            var legacy = JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(new Book { Title = "Legacy fictional book" }, LibraryStore.Json))!;
            foreach (var field in new[] { "PersonalInterest", "ReadingObligation", "WiderCanon" }) legacy.AsObject().Remove(field);
            var oldBook = System.Text.Json.JsonSerializer.Deserialize<Book>(legacy.ToJsonString(), LibraryStore.Json)!;
            store.Save(oldBook);
            check(store.FindBook(oldBook.Id) is { PersonalInterest: null, ReadingObligation: null, WiderCanon: null },
                "Existing book documents without reason fields remain unrated");
            var backup = store.Backup("reason-ratings"); saved.PersonalInterest = 2; store.Save(saved); store.Restore(backup);
            check(store.FindBook(book.Id)!.PersonalInterest == 5, "Profile backups restore reason ratings alongside reading history");
        }
        using (var reopened = new LibraryStore(root))
            check(reopened.FindBook(book.Id) is { PersonalInterest: 5, ReadingObligation: null, WiderCanon: 3 },
                "Reason ratings survive closing and reopening the profile");

        using var browsing = new LibraryStore(Path.Combine(workspace, "reason-sorting"));
        var books = Enumerable.Range(1, 65).Select(i => new Book
        {
            Title = $"Fictional choice {i:D2}", PersonalInterest = i <= 60 ? 1 : 5,
            ReadingObligation = i <= 60 ? 5 : 1, WiderCanon = i <= 60 ? 2 : 4
        }).ToList();
        books.Add(new Book { Title = "Unrated fictional choice" }); browsing.SaveBatch(books);
        foreach (var sort in new[] { LibrarySort.PersonalInterest, LibrarySort.ReadingObligation, LibrarySort.WiderCanon })
        {
            int? Value(Book value) => sort switch { LibrarySort.PersonalInterest => value.PersonalInterest,
                LibrarySort.ReadingObligation => value.ReadingObligation, _ => value.WiderCanon };
            var first = browsing.Browse(new(Sort: sort, Descending: sort != LibrarySort.ReadingObligation));
            var descending = browsing.Browse(new(Sort: sort, Descending: true, Limit: null));
            var ascending = browsing.Browse(new(Sort: sort, Limit: null));
            check(first.Total == 66 && first.Books.Count == 50 && first.Books[0].Title == "Fictional choice 61" &&
                Value(ascending.Books[^1]) == null && Value(descending.Books[^1]) == null &&
                ascending.Books.Take(65).Select(Value).SequenceEqual(ascending.Books.Take(65).Select(Value).Order()) &&
                descending.Books.Take(65).Select(Value).SequenceEqual(descending.Books.Take(65).Select(Value).OrderDescending()),
                $"{sort} sorts the entire library before paging and puts unrated last in either direction");
        }
        var keep = books[0]; keep.ReadingObligation = null; keep.Notes = "Keep personal note"; browsing.Save(keep);
        var other = books[64]; other.Notes = "Other personal note"; browsing.Save(other);
        browsing.MergeBooks(keep, other);
        var merged = browsing.FindBook(keep.Id)!;
        check(merged.PersonalInterest == 1 && merged.ReadingObligation == 1 && merged.WiderCanon == 2 &&
            merged.Notes.Contains("Alternate personal interest from merged record: 5/5") &&
            merged.Notes.Contains("Alternate wider canon rating from merged record: 4/5") &&
            merged.Notes.Contains("Keep personal note") && merged.Notes.Contains("Other personal note"),
            "Merges fill missing reasons, keep surviving ratings, and retain conflicting grades in private notes");
    }
}
