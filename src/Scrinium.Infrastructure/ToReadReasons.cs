using Scrinium.Core;
using Microsoft.Data.Sqlite;

namespace Scrinium.Infrastructure;

public sealed partial class LibraryStore
{
    public Book SaveToReadReason(Guid bookId, ToReadReason reason, int? stars)
    {
        if (!Enum.IsDefined(reason)) throw new InvalidOperationException("Choose a To-read reason.");
        if (stars is < 1 or > 5) throw new InvalidOperationException("Choose 1–5 stars, or clear the rating.");
        lock (gate)
        {
            _ = FindBook(bookId) ?? throw new InvalidOperationException("Save this book before grading its To-read reasons.");
            using var connection = Open(); using var command = connection.CreateCommand();
            // Update the stored field directly to preserve all other saved metadata, including unknown fields.
            // The statement and its change-history trigger commit together; equal grades are a no-op.
            command.CommandText = """
                UPDATE books SET document=json_set(document,$path,$stars,'$.UpdatedAt',$at)
                WHERE id=$id AND json_extract(document,$path) IS NOT $stars
                """;
            command.Parameters.AddWithValue("$id", bookId.ToString());
            command.Parameters.AddWithValue("$path", "$." + reason);
            command.Parameters.Add("$stars", SqliteType.Integer).Value = (object?)stars ?? DBNull.Value;
            command.Parameters.AddWithValue("$at", DateTimeOffset.Now.ToString("O"));
            if (command.ExecuteNonQuery() > 0) AutomaticBackup();
            return FindBook(bookId)!;
        }
    }
}
