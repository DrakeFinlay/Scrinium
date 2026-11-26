using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using PersonalLibrary.Core;
using PersonalLibrary.Infrastructure;

namespace PersonalLibrary.App;

internal sealed class ShameStatistics : StackPanel
{
    private const string SettingsKey = "shame-statistics";

    public ShameStatistics(LibraryStore store, IReadOnlyList<Book> books)
    {
        BacklogPreferences preferences;
        try { preferences = (JsonSerializer.Deserialize<BacklogPreferences>(store.Setting(SettingsKey, "{}")) ?? new()).Validated(); }
        catch (JsonException) { preferences = new(); }
        Children.Add(Ui.Heading("Shame stats", 24));
        AddText(this, "Your owned books that have never been finished. Includes To read, Unclassified, currently reading, partially read and DNF; excludes reference, music, art and excluded books. Each work counts once, even if you own several copies.");
        var scope = new ComboBox { ItemsSource = new[] { "All owned formats", "Physical copies only" }, SelectedIndex = preferences.PhysicalOnly ? 1 : 0,
            HorizontalAlignment = HorizontalAlignment.Left, MinWidth = 220, Margin = new Thickness(0, 0, 0, 12) };
        AutomationProperties.SetName(scope, "Shame stats ownership scope"); Children.Add(scope);
        var cards = new UniformGrid { Columns = 2 };
        Children.Add(cards);
        var count = Metric("Owned unread books", out var countValue, out var countDetail);
        var pages = Metric("Pages left to read", out var pageValue, out var pageDetail);
        var money = Metric("Money in unread books", out var moneyValue, out var moneyDetail);
        var time = Metric("Estimated reading hours", out var timeValue, out var timeDetail);
        foreach (var card in new[] { count, pages, money, time }) cards.Children.Add(card);
        var speedLabel = Ui.Text("", 16); Children.Add(speedLabel);
        var speed = new Slider { Minimum = BacklogPreferences.MinimumSpeed, Maximum = BacklogPreferences.MaximumSpeed,
            Value = preferences.WordsPerMinute, TickFrequency = 1, IsSnapToTickEnabled = true, SmallChange = 1, LargeChange = 10,
            MaxWidth = 650, HorizontalAlignment = HorizontalAlignment.Left, MinWidth = 280, Margin = new Thickness(0, 0, 10, 12) };
        AutomationProperties.SetName(speed, "Reading speed in words per minute"); Children.Add(speed);
        Children.Add(Ui.Button("Reset reading speed to average (238 wpm)", () => speed.Value = BacklogPreferences.DefaultSpeed));
        AddText(this, "Hours ≈ remaining pages × 250 estimated words/page ÷ your words/minute ÷ 60. Default: 238 wpm, an adult English silent-reading benchmark. Language, layout and difficulty vary; missing page counts are omitted. Audiobooks use page-equivalent reading time, not listening duration.");
        var saveStatus = Ui.Text("", 12, "MutedBrush"); Children.Add(saveStatus);
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) }; var dirty = false;
        void Save()
        {
            timer.Stop(); if (!dirty) return;
            try { store.SetSetting(SettingsKey, JsonSerializer.Serialize(preferences)); dirty = false; saveStatus.Text = "Reading speed and ownership scope saved."; }
            catch (Exception ex) { saveStatus.Text = "Could not save these preferences: " + ex.Message; }
        }
        void Changed() { dirty = true; timer.Stop(); timer.Start(); }
        timer.Tick += (_, _) => Save(); Unloaded += (_, _) => Save();
        var rates = BankOfCanadaLookup.Cached(store);
        UnreadOwnedStatistics statistics = null!;
        void Hours()
        {
            speedLabel.Text = $"Reading speed: {preferences.WordsPerMinute:N0} words/minute";
            var hours = statistics.EstimatedHours(preferences.WordsPerMinute);
            timeValue.Text = hours.HasValue ? $"{hours.Value:N1} hours" : "Unknown";
            timeDetail.Text = $"Estimated for {statistics.Books.Count - statistics.MissingPageCounts:N0} of {statistics.Books.Count:N0} books with known page counts. Move the slider to change your pace.";
        }
        void Render()
        {
            statistics = new UnreadOwnedStatistics(books, preferences.PhysicalOnly, rates);
            countValue.Text = $"{statistics.Books.Count:N0} books";
            countDetail.Text = preferences.PhysicalOnly ? "Currently owned physical copies; sold copies and loans excluded." : "Currently owned physical, ebook and audiobook editions; sold copies and loans excluded.";
            pageValue.Text = statistics.Books.Count > 0 && statistics.MissingPageCounts == statistics.Books.Count ? "Unknown" : $"{statistics.KnownRemainingPages:N0} pages";
            pageDetail.Text = $"{statistics.MissingPageCounts:N0} books missing page counts · {statistics.AlternateOwnedEditions:N0} use another owned edition. Recorded progress is subtracted proportionally; {statistics.UnusableProgressCount:N0} progress entries could not be converted and use full length.";
            var purchases = statistics.Purchases;
            moneyValue.Text = purchases.Spending.Included == 0 && (purchases.Spending.Missing > 0 || purchases.Spending.AwaitingConversion > 0) ? "Spending unknown" : $"CAD ${purchases.Spending.Amount:N2} spent";
            moneyDetail.Text = $"Recorded cost of held copies/editions; gifts excluded. {Coverage(purchases.Spending)}\n" +
                (purchases.RetailValue.Included > 0 ? $"MSRP: CAD ${purchases.RetailValue.Amount:N2} · {purchases.EstimatedRetailItems:N0} estimated values. " : "MSRP unknown. ") + Coverage(purchases.RetailValue) + "\n" +
                (rates == null ? "Foreign amounts await exchange rates. Refresh rates under Library purchases, then reopen Statistics." : $"Foreign amounts estimated at cached Bank of Canada rates for {rates.Date:yyyy-MM-dd}; reopen Statistics after refreshing rates.");
            Hours();
        }
        Render();
        speed.ValueChanged += (_, _) => { preferences = preferences with { WordsPerMinute = (int)Math.Round(speed.Value) }; Hours(); Changed(); };
        scope.SelectionChanged += (_, _) => { preferences = preferences with { PhysicalOnly = scope.SelectedIndex == 1 }; Render(); Changed(); };
    }

    private static string Coverage(PurchaseTotal total) => $"{total.Included:N0} amounts included · {total.Missing:N0} missing · {total.AwaitingConversion:N0} awaiting conversion.";
    private static Border Metric(string title, out TextBlock value, out TextBlock detail)
    {
        var body = new StackPanel(); body.Children.Add(Ui.Heading(title, 20));
        value = Ui.Heading("", 28); body.Children.Add(value);
        detail = Ui.Text("", 13, "MutedBrush"); detail.TextWrapping = TextWrapping.Wrap; body.Children.Add(detail);
        return Ui.Card(body);
    }
    private static void AddText(Panel panel, string text)
    {
        var label = Ui.Text(text, 13, "MutedBrush"); label.TextWrapping = TextWrapping.Wrap; panel.Children.Add(label);
    }
}
