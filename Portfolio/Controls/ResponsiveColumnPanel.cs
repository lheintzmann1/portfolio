using System;
using Avalonia;
using Avalonia.Controls;

namespace Portfolio.Controls;

/// <summary>
/// Responsive multi-column grid panel that reflows children into 1, MediumColumns, or
/// LargeColumns based on viewport width and gives every card in a row equal height.
/// </summary>
public sealed class ResponsiveColumnPanel : Panel
{
    public static readonly StyledProperty<int> SmallColumnsProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, int>(nameof(SmallColumns), 1);

    public static readonly StyledProperty<int> MediumColumnsProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, int>(nameof(MediumColumns), 2);

    public static readonly StyledProperty<int> LargeColumnsProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, int>(nameof(LargeColumns), 3);

    public static readonly StyledProperty<double> MediumBreakpointProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, double>(nameof(MediumBreakpoint), 768);

    public static readonly StyledProperty<double> LargeBreakpointProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, double>(nameof(LargeBreakpoint), 1024);

    public static readonly StyledProperty<double> ColumnSpacingProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, double>(nameof(ColumnSpacing), 32);

    public static readonly StyledProperty<double> RowSpacingProperty =
        AvaloniaProperty.Register<ResponsiveColumnPanel, double>(nameof(RowSpacing), 32);

    public int SmallColumns
    {
        get => GetValue(SmallColumnsProperty);
        set => SetValue(SmallColumnsProperty, value);
    }

    public int MediumColumns
    {
        get => GetValue(MediumColumnsProperty);
        set => SetValue(MediumColumnsProperty, value);
    }

    public int LargeColumns
    {
        get => GetValue(LargeColumnsProperty);
        set => SetValue(LargeColumnsProperty, value);
    }

    public double MediumBreakpoint
    {
        get => GetValue(MediumBreakpointProperty);
        set => SetValue(MediumBreakpointProperty, value);
    }

    public double LargeBreakpoint
    {
        get => GetValue(LargeBreakpointProperty);
        set => SetValue(LargeBreakpointProperty, value);
    }

    public double ColumnSpacing
    {
        get => GetValue(ColumnSpacingProperty);
        set => SetValue(ColumnSpacingProperty, value);
    }

    public double RowSpacing
    {
        get => GetValue(RowSpacingProperty);
        set => SetValue(RowSpacingProperty, value);
    }

    static ResponsiveColumnPanel()
    {
        AffectsMeasure<ResponsiveColumnPanel>(
            SmallColumnsProperty,
            MediumColumnsProperty,
            LargeColumnsProperty,
            MediumBreakpointProperty,
            LargeBreakpointProperty,
            ColumnSpacingProperty,
            RowSpacingProperty);
    }

    private int ResolveColumnCount(double fallbackWidth)
    {
        var topWidth = TopLevel.GetTopLevel(this)?.Bounds.Width;
        var referenceWidth = topWidth is > 0 ? topWidth.Value : fallbackWidth;

        if (referenceWidth >= LargeBreakpoint)
            return Math.Max(1, LargeColumns);
        if (referenceWidth >= MediumBreakpoint)
            return Math.Max(1, MediumColumns);
        return Math.Max(1, SmallColumns);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var count = Children.Count;
        if (count == 0)
            return default;

        var width = double.IsInfinity(availableSize.Width) ? 1024 : availableSize.Width;
        var cols = ResolveColumnCount(width);
        var colWidth = Math.Max(0, (width - ColumnSpacing * (cols - 1)) / cols);

        var totalHeight = 0.0;
        var rowHeight = 0.0;

        for (var i = 0; i < count; i++)
        {
            var child = Children[i];
            child.Measure(new Size(colWidth, double.PositiveInfinity));
            rowHeight = Math.Max(rowHeight, child.DesiredSize.Height);

            var isEndOfRow = (i % cols == cols - 1) || (i == count - 1);
            if (isEndOfRow)
            {
                totalHeight += rowHeight;
                if (i < count - 1)
                    totalHeight += RowSpacing;
                rowHeight = 0;
            }
        }

        return new Size(width, totalHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var count = Children.Count;
        if (count == 0)
            return finalSize;

        var cols = ResolveColumnCount(finalSize.Width);
        var colWidth = Math.Max(0, (finalSize.Width - ColumnSpacing * (cols - 1)) / cols);

        var rowCount = (count + cols - 1) / cols;
        var y = 0.0;

        for (var row = 0; row < rowCount; row++)
        {
            var start = row * cols;
            var end = Math.Min(count, start + cols);
            var rowHeight = 0.0;
            for (var i = start; i < end; i++)
                rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);

            for (var i = start; i < end; i++)
            {
                var col = i - start;
                var x = col * (colWidth + ColumnSpacing);
                Children[i].Arrange(new Rect(x, y, colWidth, rowHeight));
            }

            y += rowHeight + (row < rowCount - 1 ? RowSpacing : 0);
        }

        return finalSize;
    }
}
