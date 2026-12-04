using System.IO.Compression;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using PersonalLibrary.Core;
using PersonalLibrary.Infrastructure;

internal static class BibliographyWorkflowChecks
{
    public static void Run(string workspace, Action<bool,string> check)
    {
        using var store = new LibraryStore(Path.Combine(workspace, "bibliography-workflow"));
        var source = new Book { Title = "Synthetic bibliography source" };
        var target = new Book { Title = "The Imitation of Christ (Penguin Classics)", Author = "Thomas à Kempis" };
        var other = new Book { Title = "Synthetic Winter", Author = "Alex Winter" };
        store.SaveBatch([source, target, other]);
        const string text = "1. The Imitation of Christ — Thomas à Kempis\n2.Synthetic Winter – Alex Winter\n1001. Synthetic unfamiliar work — Example Institute";
        store.SaveBibliography(source.Id, text, null);
        var evidence = store.ReadCitationEvidence(source.Id);
        var identified = evidence.Where(c => c.Interpretation?.CanConnect == true).ToArray();
        check(identified.Length == 3 && identified.Any(c => c.Title == "Synthetic unfamiliar work" && c.Author == "Example Institute"),
            "Saving a yearless title–author list interprets numbered entries individually without a separate manual identity step");
        var local = identified.Single(c => c.Author.Contains("Kempis"));
        check(BibliographyMatches.Find(local, store.Books()).Single().Id == target.Id && store.Bibliography(source.Id).Text == text && local.Text.Length < 80,
            "Pasted reference matches a branded edition with accented author while retaining bounded original evidence and verbatim Markdown");
        var graph = store.ReadBibliographyGraph();
        check(graph.Connections.Any(edge => edge.Source == "book:" + source.Id && edge.Target == "book:" + target.Id),
            "Saving pasted text creates the matching graph edge through the normal store pipeline");
        store.SaveBibliography(source.Id, "1. Synthetic Winter — Alex Winter", store.Bibliography(source.Id).Hash);
        graph = store.ReadBibliographyGraph();
        check(!graph.Connections.Any(edge => edge.Target == "book:" + target.Id) && graph.Connections.Any(edge => edge.Target == "book:" + other.Id),
            "Replacing pasted text updates connections and removes obsolete inferred evidence without a separate reanalysis operation");
        var wrong = BibliographyMatches.ReadText("1. The Imitation of Christ — Different Writer", store.Books()).Single(c => c.Interpretation?.CanConnect == true);
        check(BibliographyMatches.Find(wrong, store.Books()).Length == 0 &&
            BibliographyMatches.Find(new(1,"test","evidence","Synthetic Winter (A Novel)","Alex Winter","test",null),store.Books()).Length == 0,
            "Author mismatches and meaningful parenthetical title differences do not collapse into local matches");
        var ambiguous = new Book { Title = target.Title, Author = target.Author }; store.Save(ambiguous);
        check(BibliographyMatches.Find(local, store.Books()).Length == 2,
            "Equally matching library records remain ambiguous instead of choosing an arbitrary target");
        var plain = BibliographyMatches.ReadText("A prose sentence — but this is not an author.", store.Books());
        check(plain.All(c => c.Interpretation?.CanConnect != true), "An ordinary lowercase prose continuation is not treated as a title–author entry");
        var unnumbered = BibliographyMatches.ReadText("Synthetic Winter — Alex Winter\nSynthetic Summer — Morgan Example", store.Books()).Where(c => c.Interpretation?.CanConnect == true).ToArray();
        check(unnumbered.Length == 2 && unnumbered.All(c => !c.Title.Contains('—') && c.Text.Length < 50),
            "Unnumbered title–author lines without blank separators remain separate references with bounded evidence");

        var epub = Path.Combine(workspace, "synthetic-numbered-endnotes.epub");
        using (var zip = ZipFile.Open(epub, ZipArchiveMode.Create))
        {
            using var writer = new StreamWriter(zip.CreateEntry("notes.xhtml").Open());
            writer.Write("""
                <html xmlns='http://www.w3.org/1999/xhtml'><body><nav><h2>Notes</h2><p>999.Navigation, Imaginary Book (City: Press, 2000).</p></nav>
                <h2><a href='nav.xhtml#notes'>NOTES</a></h2><h2>ABBREVIATIONS USED IN NOTES</h2><p>AP—Associated Press</p>
                <h2>CHAPTER ONE</h2><p id='n1'>1.Alex Winter, Synthetic Winter (City: Fictional Press, 2001), 42.</p><p id='n2'>2.Ibid., 43.</p>
                <h2>CHAPTER TWO</h2><p id='n3'>1.Ibid., 9.</p><p id='n4'>2.A complete note without a publication.</p>
                <h2>INDEX</h2><p>3.Index, Spurious Book (City: Press, 2002).</p></body></html>
                """);
        }
        var extracted = EpubBibliographyReader.Read(epub);
        var processed = CitationProcessing.Process(extracted.Entries);
        check(extracted.Entries.Length == 4 && extracted.Entries.All(c => c.Title == "" && c.Text.Length > 0) && extracted.Entries.Any(c => c.Anchor == "n1"),
            "Linked endnotes extraction retains complete numbered notes and locations, excluding navigation, abbreviation legends and indexes");
        check(processed.Any(c => c.Interpretation?.Resolution == CitationResolution.Ibid && c.Title == "Synthetic Winter") &&
            processed.Any(c => c.Section.Contains("CHAPTER TWO") && c.Interpretation is { Resolution: CitationResolution.NeedsReview, Reference: "Ibid., 9" }),
            "EPUB short references resolve within a notes chapter and never inherit Ibid across chapter boundaries");
        store.SaveEpubBibliography(source.Id, extracted);
        check(store.ReadBibliographyGraph().Connections.Any(edge => edge.Source == "book:" + source.Id && edge.Target == "book:" + other.Id),
            "Automatically extracted notes use the same interpretation and library matching pipeline as pasted citations");

        var styledNotes = Path.Combine(workspace, "synthetic-styled-notes.epub");
        using (var zip = ZipFile.Open(styledNotes, ZipArchiveMode.Create))
        using (var writer = new StreamWriter(zip.CreateEntry("notes.xhtml").Open()))
            writer.Write("""
                <html xmlns:epub='http://www.idpf.org/2007/ops'><body>
                <p><a href='actual-notes.xhtml'>Notes</a></p><p>999. Navigation only.</p>
                <section><p><a href='nav.xhtml#notes'>NOTES</a></p><p class='h5'>Chapter 1: Winter</p>
                <p id='s1'>1 . Alex Winter, Synthetic Winter (City: Press, 2001), 42.</p><p id='s2'>[2] Ibid., 43.</p>
                <p class='h2'>Chapter 2: Summer</p><p id='s3'>1. Ibid., 9.</p></section>
                <section><h2>Endnotes</h2><h3>APPENDIX</h3><ol>
                <li id='s4' epub:type='footnote'><p>Morgan Example, Synthetic Summer (Town: Press, 2002).</p>
                <p class='link_to_text'><a href='chapter.xhtml#x'>GO TO NOTE REFERENCE IN TEXT</a></p></li>
                <li id='s5'><p>A complete commentary note.</p><a role='doc-backlink' href='chapter.xhtml#y'>↩</a></li>
                </ol></section><h2>Suggestions for Further Reading</h2>
                <p>Example, Robin. <i>Synthetic Coast</i>. City: Press, 2003.</p></body></html>
                """);
        var styled = EpubBibliographyReader.Read(styledNotes);
        check(styled.Entries.Length == 6 && styled.Entries.Any(c => c.Anchor == "s1") && styled.Entries.Any(c => c.Title == "Synthetic Coast") && styled.Entries.All(c => !c.Text.Contains("Navigation only")),
            "Paragraph notes headings, spaced/bracketed numbering and implicit list items extract while outgoing contents links do not start notes sections");
        check(styled.Entries.Single(c => c.Anchor == "s4").Text == "Morgan Example, Synthetic Summer (Town: Press, 2002)." &&
            styled.Entries.Single(c => c.Anchor == "s5").Text == "A complete commentary note.",
            "Implicit endnotes retain complete evidence without duplicate nested paragraphs or navigation backlink labels");
        var styledProcessed = CitationProcessing.Process(styled.Entries);
        check(styledProcessed.Any(c => c.Section.Contains("Chapter 2") && c.Interpretation?.Resolution == CitationResolution.NeedsReview) &&
            styled.Entries.Single(c => c.Anchor == "s1").Section != styled.Entries.Single(c => c.Anchor == "s3").Section,
            "Styled paragraph chapter headings reset short-note interpretation context");

        var calibreRoot = Path.Combine(workspace, "calibre-moved-files");Directory.CreateDirectory(calibreRoot);
        var id = Guid.NewGuid();
        using(var db = new SqliteConnection($"Data Source={Path.Combine(calibreRoot,"metadata.db")};Pooling=False"))
        { db.Open();using var cmd=db.CreateCommand();cmd.CommandText="CREATE TABLE books(id INTEGER,uuid TEXT,path TEXT); CREATE TABLE data(book INTEGER,name TEXT,format TEXT); INSERT INTO books VALUES(1,$id,'New Author/New Title (1)'); INSERT INTO data VALUES(1,'Renamed file','EPUB');";cmd.Parameters.AddWithValue("$id",id.ToString());cmd.ExecuteNonQuery(); }
        var moved = Path.Combine(calibreRoot,"New Author/New Title (1)/Renamed file.epub");Directory.CreateDirectory(Path.GetDirectoryName(moved)!);File.Copy(epub,moved);
        var metadata = new CalibreMetadata("Synthetic", "Synthetic", "", "eng", null, "", "", null, "", [], [], [new("EPUB","Old Author/Old Title (1)/old.epub")], null);
        var reference = new CalibreReference(Guid.NewGuid(), id, calibreRoot, source.SelectedEdition.Id, metadata);
        var catalogBytes = File.ReadAllBytes(Path.Combine(calibreRoot,"metadata.db"));
        check(CalibreFiles.Find(reference,"EPUB") == Path.GetFullPath(moved) && catalogBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(calibreRoot,"metadata.db"))),
            "A stale Calibre file path recovers by immutable UUID without modifying Calibre's catalog");
        check(CalibreFiles.Find(reference with { BookId = Guid.NewGuid() },"EPUB") == null,
            "Missing Calibre files are not guessed from another book's title or directory");
    }
}
