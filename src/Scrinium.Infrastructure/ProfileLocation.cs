namespace Scrinium.Infrastructure;

public sealed record ProfileLocation(string Root, bool Isolated)
{
    public const string DataDirectoryVariable = "SCRINIUM_DATA_DIR";
    // Compatibility with existing installations and previously saved launch commands.
    public const string LegacyDataDirectoryVariable = "PERSONAL_LIBRARY_DATA_DIR";

    public static ProfileLocation Resolve(string localApplicationData, string? dataDirectory = null, string? legacyDataDirectory = null)
    {
        var isolated = !string.IsNullOrWhiteSpace(dataDirectory) ? dataDirectory : legacyDataDirectory;
        if (!string.IsNullOrWhiteSpace(isolated)) return new(Path.GetFullPath(isolated), true);

        var current = Path.Combine(localApplicationData, "Scrinium");
        var legacy = Path.Combine(localApplicationData, "PersonalLibrary");
        // Keep existing libraries in place: their backups and saved evidence need no migration.
        var useLegacy = !File.Exists(Path.Combine(current, "profile", "personal.sqlite"))
            && File.Exists(Path.Combine(legacy, "profile", "personal.sqlite"));
        return new(useLegacy ? legacy : current, false);
    }
}
