using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Scrinium.App;

internal sealed record StatisticsSlice(string Label, decimal Value, string Detail);

internal static class StatisticsPie
{
    private static readonly Color[] Colors =
    [
        Color.FromRgb(30, 120, 107), Color.FromRgb(172, 108, 45), Color.FromRgb(78, 105, 148),
        Color.FromRgb(153, 77, 106), Color.FromRgb(110, 123, 48), Color.FromRgb(105, 85, 145),
        Color.FromRgb(166, 73, 55), Color.FromRgb(60, 122, 146), Color.FromRgb(134, 103, 78),
        Color.FromRgb(96, 116, 102), Color.FromRgb(139, 125, 159), Color.FromRgb(185, 149, 69)
    ];

    public static Border Card(string title, string description, IReadOnlyList<StatisticsSlice> values, string empty)
    {
        var panel = new StackPanel();
        panel.Children.Add(Ui.Heading(title, 20));
        var caption = Ui.Text(description, 13, "MutedBrush");
        caption.TextWrapping = TextWrapping.Wrap;
        panel.Children.Add(caption);
        var total = values.Sum(value => value.Value);
        if (values.Count == 0)
        {
            panel.Children.Add(Ui.Text(empty, 14, "MutedBrush"));
            return Ui.Card(panel);
        }

        const double size = 148;
        var row = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };
        var pie = new Canvas { Width = size, Height = size, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 0, 15, 0) };
        AutomationProperties.SetName(pie, title);
        if (total > 0) { DockPanel.SetDock(pie, Dock.Left); row.Children.Add(pie); }
        else { var message = Ui.Text(empty, 14, "MutedBrush"); message.TextWrapping = TextWrapping.Wrap; panel.Children.Add(message); }
        var legend = new StackPanel();
        var start = -Math.PI / 2;
        var positive = values.Count(value => value.Value > 0);
        for (var index = 0; index < values.Count; index++)
        {
            var item = values[index];
            var share = total > 0 ? (double)(item.Value / total) : 0;
            var brush = new SolidColorBrush(Colors[index % Colors.Length]);
            var detail = $"{item.Label} · {item.Detail}" + (total > 0 ? $" · {share:P1}" : "");
            if (item.Value > 0)
            {
                Shape slice;
                if (positive == 1) slice = new Ellipse { Width = size, Height = size };
                else
                {
                    var end = start + Math.Tau * share;
                    var center = new Point(size / 2, size / 2);
                    var geometry = new StreamGeometry();
                    using (var context = geometry.Open())
                    {
                        context.BeginFigure(center, isFilled: true, isClosed: true);
                        context.LineTo(PointAt(start), isStroked: false, isSmoothJoin: false);
                        context.ArcTo(PointAt(end), new Size(center.X, center.Y), 0, share > .5, SweepDirection.Clockwise, true, false);
                    }
                    geometry.Freeze();
                    slice = new System.Windows.Shapes.Path { Data = geometry };
                    start = end;
                    Point PointAt(double angle) => new(center.X * (1 + Math.Cos(angle)), center.Y * (1 + Math.Sin(angle)));
                }
                slice.Fill = brush;
                slice.ToolTip = detail;
                AutomationProperties.SetName(slice, detail);
                pie.Children.Add(slice);
            }
            var legendRow = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
            var swatch = new Border { Background = brush, Width = 11, Height = 11,
                VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 3, 7, 0) };
            DockPanel.SetDock(swatch, Dock.Left);
            legendRow.Children.Add(swatch);
            var label = Ui.Text(detail, 13);
            label.TextWrapping = TextWrapping.Wrap;
            label.Margin = new Thickness(0);
            legendRow.Children.Add(label);
            legend.Children.Add(legendRow);
        }
        var scroll = Ui.Scroll(legend);
        scroll.MaxHeight = 240;
        row.Children.Add(scroll);
        panel.Children.Add(row);
        return Ui.Card(panel);
    }
}
