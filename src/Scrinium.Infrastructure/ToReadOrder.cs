using Microsoft.Data.Sqlite;
using Scrinium.Core;
using System.Text.Json;

namespace Scrinium.Infrastructure;

public sealed partial class LibraryStore
{
    private static bool InToRead(Book book) => !book.Excluded && book.Status == ReadingStatus.ToRead
        && (book.Goodreads is not { } source || !GoodreadsImporter.IsOutsideScope(source.Fields));

    private static List<Book> ToReadOrderChanges(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT document FROM books
            WHERE json_extract(document,'$.Status')='ToRead'
                AND coalesce(json_extract(document,'$.Excluded'),0)=0
                AND json_extract(document,'$.ToReadPosition') IS NOT NULL
            ORDER BY json_extract(document,'$.ToReadPosition'), json_extract(document,'$.Title') COLLATE NOCASE, id
            """;
        var ordered = new List<Book>();
        using (var reader = command.ExecuteReader())
            while (reader.Read())
            {
                // Renumber the saved document, without hydrating unrelated source metadata.
                var book = JsonSerializer.Deserialize<Book>(reader.GetString(0), Json)
                    ?? throw new InvalidDataException("Invalid book data.");
                ReadingRules.Validate(book);
                if (InToRead(book)) ordered.Add(book);
            }
        var changes = new List<Book>();
        for (var index = 0; index < ordered.Count; index++)
        {
            var book = ordered[index];
            if (book.ToReadPosition == index + 1) continue;
            book.ToReadPosition = index + 1;
            book.ToReadPositionIsLocal = true;
            changes.Add(book);
        }
        return changes;
    }

    private static int CompactToReadOrder(SqliteConnection connection, SqliteTransaction transaction)
    {
        var changes = ToReadOrderChanges(connection, transaction);
        WriteBooks(connection, transaction, changes);
        return changes.Count;
    }

    public int RenumberToReadOrder()
    {
        lock (gate)
        {
            using var connection = Open();
            if (ToReadOrderChanges(connection).Count == 0) return 0;
            PreviewBackup(Backup("pre-to-read-renumber"));
            using var transaction = connection.BeginTransaction();
            var changed = CompactToReadOrder(connection, transaction);
            transaction.Commit();
            AutomaticBackup();
            return changed;
        }
    }
}
