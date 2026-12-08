using Scrinium.Core;
using Scrinium.Infrastructure;

internal static class ProfileLocationChecks
{
    public static void Run(string workspace, Action<bool, string> check)
    {
        var appData = Path.Combine(workspace, "profile-location");
        var current = Path.Combine(appData, "Scrinium");
        var legacy = Path.Combine(appData, "PersonalLibrary");
        check(ProfileLocation.Resolve(appData) == new ProfileLocation(current, false) && !Directory.Exists(appData),
            "New installs select the Scrinium profile location without creating or changing a profile");
        Guid bookId;
        using (var store = new LibraryStore(legacy))
        {
            var book = new Book { Title = "A synthetic legacy library", Notes = "Retain my writing" };
            store.Save(book); bookId = book.Id;
            store.SaveBibliography(bookId, "Original synthetic evidence", null);
            store.SetSetting("theme", "dark");
            store.Backup("pre-rebrand-check");
        }
        var before = Directory.EnumerateFiles(legacy, "*", SearchOption.AllDirectories)
            .ToDictionary(path => path, path => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
        var resolved = ProfileLocation.Resolve(appData);
        check(resolved == new ProfileLocation(legacy, false) && before.All(entry =>
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(entry.Key))) == entry.Value),
            "An existing library is selected in place with all profile and backup bytes unchanged");
        using (var store = new LibraryStore(resolved.Root))
            check(store.FindBook(bookId)?.Notes == "Retain my writing" && store.Bibliography(bookId).Text == "Original synthetic evidence"
                && store.Setting("theme", "") == "dark" && store.Changes(bookId).Count > 0,
                "Scrinium reopens legacy books, settings, bibliography evidence and change history");
        var isolated = Path.Combine(workspace, "isolated-new-brand");
        var oldOverride = Path.Combine(workspace, "isolated-legacy-command");
        check(ProfileLocation.Resolve(appData, isolated, oldOverride) == new ProfileLocation(isolated, true)
            && ProfileLocation.Resolve(appData, " ", oldOverride) == new ProfileLocation(oldOverride, true),
            "The Scrinium profile override wins and legacy isolated launch commands remain isolated");
        Directory.CreateDirectory(current);
        check(ProfileLocation.Resolve(appData).Root == legacy,
            "An empty Scrinium folder cannot hide an existing legacy library");
        using (var store = new LibraryStore(current)) store.Save(new Book { Title = "A distinct current library" });
        check(ProfileLocation.Resolve(appData).Root == current && File.Exists(Path.Combine(legacy, "profile", "personal.sqlite")),
            "An existing Scrinium library takes precedence without merging or deleting either profile");
    }
}
