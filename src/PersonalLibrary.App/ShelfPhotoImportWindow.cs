using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using PersonalLibrary.Core;
using PersonalLibrary.Infrastructure;

namespace PersonalLibrary.App;

internal sealed class ShelfPhotoImportWindow : Window
{
    private CancellationTokenSource? scan;
    private bool busy;
    private bool closeAfterScan;

    public ShelfPhotoImportWindow(LibraryStore store)
    {
        Title = "Import books from shelf photos";
        Width = 1080; Height = 800; MinWidth = 850; MinHeight = 620;
        Style = (Style)Application.Current.FindResource(typeof(Window));
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel { Margin = new Thickness(22) }; Content = root;
        var header = new StackPanel(); DockPanel.SetDock(header, Dock.Top); root.Children.Add(header);
        header.Children.Add(Ui.Heading("Books from shelf photos"));
        var help = Ui.Text("Choose clear shelf or spine photos. Offline OCR reads all four orientations. Review each result: text from neighboring spines can mix. Select title/author text below, correct it, then find or add one book at a time. Nothing is added until you save the book editor.", 13, "MutedBrush");
        help.TextWrapping = TextWrapping.Wrap; header.Children.Add(help);
        var controls = new WrapPanel(); header.Children.Add(controls);
        var choose = Ui.Button("Choose shelf photos…", () => { }, true); controls.Children.Add(choose);
        var cancel = Ui.Button("Cancel scan", () => scan?.Cancel()); cancel.IsEnabled = false; controls.Children.Add(cancel);
        var status = Ui.Text("For crowded shelves, use close-ups or crop photos to a few spines first.", 13, "MutedBrush");
        status.TextWrapping = TextWrapping.Wrap; header.Children.Add(status);
        var footer = new StackPanel(); DockPanel.SetDock(footer, Dock.Bottom); root.Children.Add(footer);
        var title = Ui.Input(footer, "Book title (review and correct OCR)");
        var author = Ui.Input(footer, "Author (optional)");
        title.MaxLength = author.MaxLength = 512;
        var actions = new WrapPanel(); footer.Children.Add(actions);
        var results = new TabControl(); root.Children.Add(results);
        string SelectedText() => results.SelectedItem is TabItem { Content: TextBox text } ? text.SelectedText.Trim() : "";
        actions.Children.Add(Ui.Button("Selection → title", () => { if (SelectedText() is { Length: > 0 } value) title.Text = value; }));
        actions.Children.Add(Ui.Button("Selection → author", () => { if (SelectedText() is { Length: > 0 } value) author.Text = value; }));
        actions.Children.Add(Ui.Button("Find / add this book…", () =>
        {
            if (string.IsNullOrWhiteSpace(title.Text)) { status.Text = "Enter or select a book title first."; return; }
            var lookup = new MetadataLookupWindow(title.Text.Trim(), author.Text.Trim(), editBook: true, store: store, addBook: true) { Owner = this };
            if (lookup.ShowDialog() != true) return;
            if (lookup.ExistingBook is { } existing)
            {
                new BookEditor(store, existing) { Owner = this }.ShowDialog();
                status.Text = "Opened an existing book. Review Physical ownership in Book & editions if needed.";
                return;
            }
            var book = lookup.ManualBook ?? new Book();
            book.SelectedEdition.Holdings.Add("Physical");
            var editor = new BookEditor(store, book) { Owner = this };
            if (lookup.SelectedMatch is { } match) editor.ApplyMetadata(match, lookup.SelectedEdition, lookup.SelectedCover);
            editor.ShowDialog();
            status.Text = store.FindBook(book.Id) != null ? $"Saved: {book.Title}. Select the next book's text, or close when finished." : "Book was not saved. You can correct the fields and try again.";
        }));
        actions.Children.Add(Ui.Button("Close", Close));
        Closing += (_, args) =>
        {
            if (busy) { args.Cancel = true; closeAfterScan = true; scan?.Cancel(); }
        };
        choose.Click += async (_, _) =>
        {
            var picker = new OpenFileDialog { Title = "Choose shelf photos", Multiselect = true, Filter = "Photos|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff" };
            if (picker.ShowDialog(this) != true) return;
            using var operation = new CancellationTokenSource(); scan = operation;
            busy = true; choose.IsEnabled = false; cancel.IsEnabled = true;
            var folder = Path.Combine(Path.GetTempPath(), "PersonalLibrary-shelf-" + Guid.NewGuid().ToString("N"));
            var prepared = Path.Combine(folder, "prepared.png");
            var failures = new List<string>(); var completed = 0;
            try
            {
                Directory.CreateDirectory(folder);
                foreach (var path in picker.FileNames.Order(StringComparer.OrdinalIgnoreCase))
                for (var rotation = 0; rotation < 4; rotation++)
                {
                    operation.Token.ThrowIfCancellationRequested();
                    status.Text = $"Reading {Path.GetFileName(path)} · {rotation * 90}° · {completed} results ready…";
                    try
                    {
                        var turns = rotation;
                        await Task.Run(() => PhotoPageImage.Prepare(path, PhotoArea.Whole, true, prepared, turns), operation.Token);
                        var page = await BibliographyOcr.ReadAsync(prepared, operation.Token, wholePageOnly: true);
                        var text = new TextBox { Text = string.Join(Environment.NewLine, page.Lines.Select(line => line.Text)),
                            AcceptsReturn = true, AcceptsTab = true, TextWrapping = TextWrapping.Wrap,
                            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(10) };
                        System.Windows.Automation.AutomationProperties.SetName(text, "Recognized shelf text");
                        var tab = new TabItem { Header = $"{Path.GetFileName(path)} · {rotation * 90}°", Content = text };
                        results.Items.Add(tab); if (results.SelectedItem == null) results.SelectedItem = tab;
                        completed++;
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex) { failures.Add($"{Path.GetFileName(path)} {rotation * 90}°: {ex.Message}"); }
                }
                status.Text = $"Scan finished · {completed} orientation results. Review text and add books below.";
            }
            catch (OperationCanceledException) { status.Text = $"Scan cancelled · {completed} completed results remain available."; }
            catch (Exception ex) { status.Text = "Could not scan photos: " + ex.Message; }
            finally
            {
                scan = null; busy = false; choose.IsEnabled = true; cancel.IsEnabled = false;
                if (failures.Count > 0) status.Text += "\n" + string.Join("\n", failures);
                try { if (File.Exists(prepared)) File.Delete(prepared); if (Directory.Exists(folder)) Directory.Delete(folder); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                if (closeAfterScan) Close();
            }
        };
    }
}
