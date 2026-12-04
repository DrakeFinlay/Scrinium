using System.Text.Json;
using Microsoft.Data.Sqlite;
using Scrinium.Core;
using Scrinium.Infrastructure;

internal static class ToReadOrderChecks
{
    public static void Run(string workspace, Action<bool, string> check, Action<Action, string> reject)
    {
        using (var store = new LibraryStore(Path.Combine(workspace, "delete-to-read")))
        {
            var first = Ranked("First", 1);
            var second = Ranked("Second", 2); second.Notes = "Preserve my notes"; second.Shelves.Add("Research");
            var third = Ranked("Third", 3); third.ToReadGroups.Add("Later");
            var unknown = Ranked("Unknown", null);
            var excluded = Ranked("Excluded", 88); excluded.Excluded = true;
            var read = Ranked("Read", 99); ReadingRules.Classify(read, ReadingStatus.Read);
            store.SaveBatch([first, second, third, unknown, excluded, read]);
            store.SetSetting("unrelated", "retained");
            store.SaveBibliography(second.Id, "Keep source evidence", null);
            var before = store.Books().ToDictionary(book => book.Id);
            var removal = store.RemoveBooks([store.FindBook(first.Id)!]);
            check(removal.Removed == 1 && store.Browse(new(Limit: null)).Books.Select(book => book.ToReadPosition)
                .SequenceEqual(new int?[] { 1, 2, null }),
                "Deleting number one renumbers the remaining To-read list from one and leaves unknown positions last");
            check(store.FindBook(second.Id) is { ToReadPosition: 1, ToReadPositionIsLocal: true, Notes: "Preserve my notes" }
                && store.FindBook(third.Id) is { ToReadPosition: 2, ToReadPositionIsLocal: true }
                && store.Bibliography(second.Id).Text == "Keep source evidence" && store.Setting("unrelated", "") == "retained"
                && UnchangedApartFromRank(before[second.Id], store.FindBook(second.Id)!)
                && UnchangedApartFromRank(before[third.Id], store.FindBook(third.Id)!),
                "Renumbering preserves other book fields, saved evidence and settings and makes shifted positions local");
            check(new[] { unknown, excluded, read }.All(book => Same(before[book.Id], store.FindBook(book.Id)!))
                && LibraryStore.ChangeFields(store.Changes(second.Id).First()).Select(field => field.Field)
                    .Order().SequenceEqual(new[] { "ToReadPosition", "ToReadPositionIsLocal" }.Order()),
                "Unknown, excluded and non-To-read records stay byte-equivalent and shifted positions have change history");
            var beforeLastRemoval = store.FindBook(second.Id)!;
            var beforeChanges = store.Changes(second.Id).Count;
            store.RemoveBooks([store.FindBook(third.Id)!]);
            check(Same(beforeLastRemoval, store.FindBook(second.Id)!) && store.Changes(second.Id).Count == beforeChanges,
                "Deleting the last numbered book does not rewrite earlier books or create extra history");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "renumber-field-scope")))
        {
            var first = Ranked("Remove this first", 1);
            var sourced = Ranked("Retain saved metadata", 3);
            sourced.SelectedEdition.Label = "Goodreads edition";
            sourced.Goodreads = new("field-scope-source", new() { ["Publisher"] = "Hydrated source publisher" }, [], sourced.SelectedEdition.Id, null);
            store.SaveBatch([first, sourced]);
            Book RawBook()
            {
                using var connection = new SqliteConnection($"Data Source={Path.Combine(store.Profile, "personal.sqlite")};Pooling=False");
                connection.Open(); using var command = connection.CreateCommand();
                command.CommandText = "SELECT document FROM books WHERE id=$id";
                command.Parameters.AddWithValue("$id", sourced.Id.ToString());
                return JsonSerializer.Deserialize<Book>((string)command.ExecuteScalar()!, LibraryStore.Json)!;
            }
            var before = RawBook();
            store.RemoveBooks([first]);
            check(store.FindBook(sourced.Id)!.SelectedEdition.Publisher == "Hydrated source publisher"
                && RawBook().SelectedEdition.Publisher == null && UnchangedApartFromRank(before, RawBook()),
                "Renumbering changes only saved order fields and timestamp, without persisting unrelated hydrated source metadata");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "batch-delete-order")))
        {
            var books = Enumerable.Range(1, 75).Select(index => Ranked($"Queue {index:000}", index)).ToArray();
            store.SaveBatch(books);
            var removed = new[] { books[0], books[35], books[74] };
            store.RemoveBooks(removed);
            var survivors = books.Where(book => !removed.Contains(book)).Select(book => book.Id).ToArray();
            var ordered = store.Browse(new(Limit: null)).Books;
            check(ordered.Select(book => book.Id).SequenceEqual(survivors)
                && ordered.Select(book => book.ToReadPosition).SequenceEqual(Enumerable.Range(1, 72).Select(index => (int?)index))
                && store.Browse(new(Descending: true, Limit: null)).Books.Select(book => book.Id).SequenceEqual(survivors.Reverse()),
                "Bulk first/middle/last deletion closes gaps across all books beyond the first fifty, independently of display direction");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "status-leaves-to-read")))
        {
            var books = Enumerable.Range(1, 5).Select(index => Ranked($"Status {index}", index)).ToArray();
            store.SaveBatch(books);
            ReadingRules.Start(books[0], null); store.SaveFromEditor(books[0]);
            check(store.Browse(new(Limit: null)).Books.Select(book => book.ToReadPosition).SequenceEqual(new int?[] { 1, 2, 3, 4 })
                && store.FindBook(books[0].Id) is { Status: ReadingStatus.CurrentlyReading, ToReadPosition: 1 },
                "Starting a reading closes the To-read gap while retaining the departing book's recorded position");
            var second = store.FindBook(books[1].Id)!; var fourth = store.FindBook(books[3].Id)!;
            ReadingRules.Classify(second, ReadingStatus.Read); fourth.Excluded = true;
            store.SaveBatch([second, fourth], ("batch-order-check", "saved"));
            check(store.Browse(new(Limit: null)).Books.Select(book => book.Id).SequenceEqual(new[] { books[2].Id, books[4].Id })
                && store.Browse(new(Limit: null)).Books.Select(book => book.ToReadPosition).SequenceEqual(new int?[] { 1, 2 })
                && store.Setting("batch-order-check", "") == "saved",
                "Bulk status and exclusion changes renumber the surviving To-read list together with the batch setting");
            var stale = store.FindBook(books[2].Id)!;
            var updated = LibraryStore.Clone(stale); updated.Notes = "Changed since removal preview"; store.Save(updated);
            var snapshot = JsonSerializer.Serialize(store.Books(), LibraryStore.Json);
            reject(() => store.RemoveBooks([stale]), "A stale removal preview is rejected before renumbering or deletion");
            check(JsonSerializer.Serialize(store.Books(), LibraryStore.Json) == snapshot,
                "Rejecting a stale removal leaves every saved book and position unchanged");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "renumber-legacy-gaps")))
        {
            var beta = Ranked("Beta tie", 4); var alpha = Ranked("Alpha tie", 4);
            var tail = Ranked("Tail", 12); var unknown = Ranked("Unknown", null);
            var reference = Ranked("Reference", 42); reference.Status = ReadingStatus.ReferenceOnly;
            store.SaveBatch([beta, alpha, tail, unknown, reference]);
            store.RemoveBooks([reference]);
            check(store.FindBook(alpha.Id)!.ToReadPosition == 4 && store.FindBook(tail.Id)!.ToReadPosition == 12,
                "Deleting a book outside To read does not change unrelated To-read priorities");
            var changed = store.RenumberToReadOrder();
            var numbered = store.Browse(new(Limit: null)).Books;
            var backups = Directory.GetFiles(store.BackupDirectory, "pre-to-read-renumber-*.zip");
            check(changed == 3 && numbered.Select(book => book.Id).SequenceEqual(new[] { alpha.Id, beta.Id, tail.Id, unknown.Id })
                && numbered.Select(book => book.ToReadPosition).SequenceEqual(new int?[] { 1, 2, 3, null })
                && backups.Length == 1 && store.PreviewBackup(backups[0]).Books == 4,
                "Renumber action repairs existing gaps and ties in displayed order after verifying a restorable full backup");
            var snapshot = JsonSerializer.Serialize(store.Books(), LibraryStore.Json);
            var history = numbered.ToDictionary(book => book.Id, book => store.Changes(book.Id).Count);
            check(store.RenumberToReadOrder() == 0 && JsonSerializer.Serialize(store.Books(), LibraryStore.Json) == snapshot
                && history.All(entry => store.Changes(entry.Key).Count == entry.Value)
                && Directory.GetFiles(store.BackupDirectory, "pre-to-read-renumber-*.zip").Length == 1,
                "An already consecutive list is an idempotent no-op with no extra history or repair backups");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "order-transaction-rollback")))
        {
            var first = Ranked("Rollback first", 1); var next = Ranked("Rollback next", 2);
            store.SaveBatch([first, next]);
            using (var connection = new SqliteConnection($"Data Source={Path.Combine(store.Profile, "personal.sqlite")};Pooling=False"))
            {
                connection.Open(); using var command = connection.CreateCommand();
                command.CommandText = $"CREATE TRIGGER reject_order_update BEFORE UPDATE ON books WHEN old.id='{next.Id}' BEGIN SELECT RAISE(ABORT,'Synthetic renumber failure'); END";
                command.ExecuteNonQuery();
            }
            var snapshot = JsonSerializer.Serialize(store.Books(), LibraryStore.Json);
            var history = store.Changes(first.Id).Count;
            var failed = false;
            try { store.RemoveBooks([first]); } catch (SqliteException) { failed = true; }
            check(failed && JsonSerializer.Serialize(store.Books(), LibraryStore.Json) == snapshot && store.Changes(first.Id).Count == history,
                "A renumber write failure rolls back the deletion, remaining ranks and change-history events together");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "merge-to-read-order")))
        {
            var keep = Ranked("Keep", 1); var duplicate = Ranked("Duplicate", 2); var tail = Ranked("After merge", 3);
            store.SaveBatch([keep, duplicate, tail]);
            store.MergeBooks(keep, duplicate);
            check(store.FindBook(duplicate.Id) == null && store.Browse(new(Limit: null)).Books.Select(book => book.ToReadPosition)
                .SequenceEqual(new int?[] { 1, 2 }) && store.FindBook(tail.Id)!.ToReadPositionIsLocal,
                "Merging duplicate To-read records closes the removed record's gap in the same transaction");
        }

        using (var store = new LibraryStore(Path.Combine(workspace, "source-refresh-after-renumber")))
        {
            var csv = Path.Combine(workspace, "synthetic-order-refresh.csv");
            File.WriteAllText(csv, "Book Id,Title,Author,Exclusive Shelf,Bookshelves with positions\n1001,Source First,Fictional Author,to-read,to-read (#1)\n1002,Source Second,Fictional Author,to-read,to-read (#2)\n1003,Source Third,Fictional Author,to-read,to-read (#3)\n");
            store.ApplyGoodreads(GoodreadsImporter.Preview(store, csv));
            store.RemoveBooks([store.Books().Single(book => book.Goodreads!.BookId == "1001")]);
            store.ApplyGoodreads(GoodreadsImporter.Preview(store, csv));
            check(store.Browse(new(Limit: null)).Books.Select(book => book.ToReadPosition).SequenceEqual(new int?[] { 1, 2 })
                && store.Books().Count == 2 && store.Books().All(book => book.ToReadPositionIsLocal),
                "Goodreads refresh preserves locally compacted ranks and cannot re-add a deliberately removed book");
        }
    }

    private static Book Ranked(string title, int? rank) => new() { Title = title, ToReadPosition = rank };
    private static bool Same(Book before, Book after) => JsonSerializer.Serialize(before, LibraryStore.Json) == JsonSerializer.Serialize(after, LibraryStore.Json);
    private static bool UnchangedApartFromRank(Book before, Book after)
    {
        var copy = LibraryStore.Clone(after);
        copy.ToReadPosition = before.ToReadPosition; copy.ToReadPositionIsLocal = before.ToReadPositionIsLocal; copy.UpdatedAt = before.UpdatedAt;
        return Same(before, copy);
    }
}
