using System.Windows;
using System.Windows.Controls;
using Scrinium.Core;
using Scrinium.Infrastructure;

namespace Scrinium.App;

internal sealed class LibraryPurchases : StackPanel
{
    public LibraryPurchases(LibraryStore store, IReadOnlyList<Book> books)
    {
        var rates = BankOfCanadaLookup.Cached(store);
        var statistics = new PurchaseStatistics(books, rates);
        Children.Add(Ui.Heading("Library purchases", 24));
        var lifetime = new TabItem { Header = "Lifetime" };
        var current = new TabItem { Header = "Current library" };
        var scopes = new TabControl();
        scopes.Items.Add(lifetime);
        scopes.Items.Add(current);
        RenderScopes();

        if (statistics.HasForeignAmounts)
        {
            var tools = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            var refresh = new Button { Content = "Refresh exchange rates" };
            var status = Ui.Text(RateCaption(), 13, "MutedBrush");
            status.Margin = new Thickness(6, 9, 10, 8);
            status.TextWrapping = TextWrapping.Wrap;
            tools.Children.Add(refresh);
            tools.Children.Add(status);
            Children.Add(tools);
            CancellationTokenSource? pending = null;
            refresh.Click += async (_, _) => await Fetch();
            Loaded += async (_, _) => { if (rates == null) await Fetch(); };
            Unloaded += (_, _) => pending?.Cancel();

            string RateCaption() => rates == null
                ? "Exchange rates are needed to include foreign amounts."
                : $"Converted at Bank of Canada rates for {rates.Date:yyyy-MM-dd}. Foreign amounts are estimated in CAD.";

            async Task Fetch()
            {
                if (pending != null) return;
                using var request = new CancellationTokenSource();
                pending = request;
                refresh.IsEnabled = false;
                status.Text = "Checking Bank of Canada exchange rates…";
                try
                {
                    var fetched = await new BankOfCanadaLookup().FetchAsync(request.Token);
                    request.Token.ThrowIfCancellationRequested();
                    BankOfCanadaLookup.Save(store, fetched);
                    rates = fetched;
                    statistics = new PurchaseStatistics(books, rates);
                    RenderScopes();
                    status.Text = RateCaption();
                }
                catch (OperationCanceledException) when (request.IsCancellationRequested) { }
                catch (Exception)
                {
                    status.Text = "Could not refresh exchange rates. " + RateCaption();
                }
                finally
                {
                    pending = null;
                    refresh.IsEnabled = true;
                }
            }
        }
        Children.Add(scopes);

        void RenderScopes()
        {
            lifetime.Content = Scope(statistics, current: false);
            current.Content = Scope(new PurchaseStatistics(books, rates, currentOnly: true), current: true);
        }
    }

    private static StackPanel Scope(PurchaseStatistics statistics, bool current)
    {
        var panel = new StackPanel { Margin = new Thickness(4, 10, 4, 0) };
        panel.Children.Add(Ui.Text(current ? "Copies and editions you currently own." : "Includes sold copies and other recorded purchases.", 13, "MutedBrush"));
        var totals = new Grid();
        totals.ColumnDefinitions.Add(new ColumnDefinition());
        totals.ColumnDefinitions.Add(new ColumnDefinition());
        var retail = new StackPanel();
        var spending = new StackPanel();
        RenderTotal(retail, "Library MSRP", "Average MSRP per book", statistics.RetailValue, statistics.EstimatedRetailItems);
        RenderTotal(spending, current ? "Spent on current library" : "Total spent", "Average spent per book", statistics.Spending);
        totals.Children.Add(Ui.Card(retail));
        var spendingCard = Ui.Card(spending);
        Grid.SetColumn(spendingCard, 1);
        totals.Children.Add(spendingCard);
        panel.Children.Add(totals);
        var conditionSpending = new Grid();
        conditionSpending.ColumnDefinitions.Add(new ColumnDefinition());
        conditionSpending.ColumnDefinitions.Add(new ColumnDefinition());
        var newBooks = new StackPanel();
        RenderTotal(newBooks, "Spent on new books", null, statistics.SpendingOnNew);
        conditionSpending.Children.Add(Ui.Card(newBooks));
        var usedBooks = new StackPanel();
        RenderTotal(usedBooks, "Spent on used books", null, statistics.SpendingOnUsed);
        var usedCard = Ui.Card(usedBooks);
        Grid.SetColumn(usedCard, 1);
        conditionSpending.Children.Add(usedCard);
        panel.Children.Add(conditionSpending);
        var unknown = statistics.SpendingWithUnknownCondition;
        var unknownCondition = Ui.Text($"Unknown condition · CAD ${unknown.Amount:N2} recorded · " +
            $"{unknown.Included:N0} included · {unknown.Missing:N0} missing amount · {unknown.AwaitingConversion:N0} awaiting conversion. " +
            "Spending uses price paid; gifts and library loans are excluded.", 13, "MutedBrush");
        unknownCondition.TextWrapping = TextWrapping.Wrap;
        unknownCondition.Margin = new Thickness(12, 0, 12, 10);
        panel.Children.Add(unknownCondition);
        if (!current && statistics.SaleProceeds is { } sales && sales.Included + sales.Missing + sales.AwaitingConversion > 0)
        {
            var proceeds = new StackPanel();
            RenderTotal(proceeds, "Sale proceeds", null, sales);
            panel.Children.Add(Ui.Card(proceeds));
        }
        var charts = new Grid();
        charts.ColumnDefinitions.Add(new ColumnDefinition());
        charts.ColumnDefinitions.Add(new ColumnDefinition());
        charts.Children.Add(PieCard("Bought new vs. used", statistics.Conditions, statistics.UnknownCondition, "condition"));
        var vendors = PieCard("Purchased from", statistics.Vendors, statistics.UnknownVendor, "vendor");
        Grid.SetColumn(vendors, 1);
        charts.Children.Add(vendors);
        panel.Children.Add(charts);
        panel.Children.Add(StatisticsPie.Card("Spending by purchase place",
            "Recorded price paid in CAD, not copy count. Missing prices stay unknown; unassigned places are grouped separately.",
            statistics.SpendingByVendor.Select(group => new StatisticsSlice(group.Label, group.Total.Amount,
                (group.Total.Included > 0 ? $"CAD ${group.Total.Amount:N2}" : "No recorded amount") +
                $" · {group.Total.Included:N0} included · {group.Total.Missing:N0} missing amount" +
                (group.Total.AwaitingConversion > 0 ? $" · {group.Total.AwaitingConversion:N0} awaiting conversion" : ""))).ToArray(),
            "No positive spending in CAD to chart yet. Recorded zeros, missing prices and amounts awaiting conversion are listed when available."));
        return panel;
    }

    private static void RenderTotal(Panel panel, string title, string? averageLabel, PurchaseTotal total, int estimated = 0)
    {
        panel.Children.Clear();
        panel.Children.Add(Ui.Heading(title, 20));
        var value = total.Included == 0 ? "No total yet" : $"CAD ${total.Amount:N2}";
        panel.Children.Add(Ui.Heading(value, 28));
        var average = total.Included == 0 ? "—" : $"CAD ${total.Amount / total.Included:N2}";
        if (averageLabel != null) panel.Children.Add(Ui.Text($"{averageLabel} · {average}", 15));
        var coverage = $"{total.Included:N0} included · {total.Missing:N0} missing amount";
        if (total.AwaitingConversion > 0) coverage += $" · {total.AwaitingConversion:N0} awaiting conversion";
        if (estimated > 0) coverage += $" · {estimated:N0} estimated MSRP";
        var detail = Ui.Text(coverage, 13, "MutedBrush");
        detail.TextWrapping = TextWrapping.Wrap;
        panel.Children.Add(detail);
    }

    private static Border PieCard(string title, IReadOnlyList<PurchaseCount> counts, int missing, string field) =>
        StatisticsPie.Card(title,
            $"By copy or edition count · {counts.Sum(item => item.Count):N0} recorded · {missing:N0} without {field}",
            counts.Select(item => new StatisticsSlice(item.Label, item.Count, $"{item.Count:N0}")).ToArray(),
            $"No purchase {field} recorded yet.");
}
