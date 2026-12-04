using Microsoft.Data.Sqlite;
using PersonalLibrary.Core;

namespace PersonalLibrary.Infrastructure;

public static class CalibreFiles
{
    public static string? Find(CalibreReference source, string format)
    {
        foreach (var file in source.Metadata.Files.Where(file => file.Format.Equals(format, StringComparison.OrdinalIgnoreCase)))
        {
            var saved = CalibreImporter.ResolvePath(source.LibraryFolder, file.RelativePath);
            if (File.Exists(saved)) return saved;
        }
        // Calibre can rename an author/title directory independently of a
        // Personal Library refresh. Resolve the immutable source UUID read-only.
        var catalog = Path.Combine(source.LibraryFolder, "metadata.db");
        if (!File.Exists(catalog)) return null;
        try
        {
            using var db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = catalog, Mode = SqliteOpenMode.ReadOnly, Pooling = false, DefaultTimeout = 2 }.ToString());
            db.Open(); using var command = db.CreateCommand();
            command.CommandText = "SELECT books.path,data.name,data.format FROM books JOIN data ON data.book=books.id WHERE books.uuid=$uuid AND upper(data.format)=upper($format)";
            command.Parameters.AddWithValue("$uuid", source.BookId.ToString()); command.Parameters.AddWithValue("$format", format);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var path = CalibreImporter.ResolvePath(source.LibraryFolder, Path.Combine(reader.GetString(0), reader.GetString(1) + "." + reader.GetString(2).ToLowerInvariant()));
                if (File.Exists(path)) return path;
            }
        }
        catch (SqliteException) { }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return null;
    }
}
