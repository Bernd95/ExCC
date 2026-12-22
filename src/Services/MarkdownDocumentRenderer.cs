using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace ExCC.Services;

public static class MarkdownDocumentRenderer
{
    private static readonly Regex HeadingPattern = new(@"^(#{1,6})\s+(.+)$", RegexOptions.Compiled);
    private static readonly Regex UnorderedListPattern = new(@"^\s*[-*+]\s+(.+)$", RegexOptions.Compiled);
    private static readonly Regex OrderedListPattern = new(@"^\s*\d+\.\s+(.+)$", RegexOptions.Compiled);
    private static readonly Regex QuotePattern = new(@"^\s*>\s?(.*)$", RegexOptions.Compiled);
    private static readonly Regex InlinePattern = new(@"\*\*(.+?)\*\*|`([^`]+)`|\*(.+?)\*", RegexOptions.Compiled);

    public static FlowDocument Render(string markdown)
    {
        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 14,
            PagePadding = new Thickness(0)
        };
        List? currentList = null;
        TextMarkerStyle? currentListStyle = null;

        foreach (var line in markdown.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                currentList = null;
                currentListStyle = null;
                continue;
            }

            var headingMatch = HeadingPattern.Match(line);
            if (headingMatch.Success)
            {
                currentList = null;
                currentListStyle = null;
                var heading = new Paragraph
                {
                    FontSize = Math.Max(16, 26 - headingMatch.Groups[1].Length * 2),
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 12, 0, 8)
                };
                AddInlineContent(heading.Inlines, headingMatch.Groups[2].Value);
                document.Blocks.Add(heading);
                continue;
            }

            var quoteMatch = QuotePattern.Match(line);
            if (quoteMatch.Success)
            {
                currentList = null;
                currentListStyle = null;
                var quote = new Paragraph
                {
                    BorderBrush = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                    BorderThickness = new Thickness(3, 0, 0, 0),
                    Padding = new Thickness(10, 2, 0, 2),
                    Margin = new Thickness(0, 4, 0, 10),
                    Foreground = Brushes.DimGray
                };
                AddInlineContent(quote.Inlines, quoteMatch.Groups[1].Value);
                document.Blocks.Add(quote);
                continue;
            }

            var unorderedMatch = UnorderedListPattern.Match(line);
            var orderedMatch = OrderedListPattern.Match(line);
            if (unorderedMatch.Success || orderedMatch.Success)
            {
                var listStyle = unorderedMatch.Success ? TextMarkerStyle.Disc : TextMarkerStyle.Decimal;
                if (currentList is null || currentListStyle != listStyle)
                {
                    currentList = new List
                    {
                        MarkerStyle = listStyle,
                        Margin = new Thickness(0, 0, 0, 10),
                        Padding = new Thickness(24, 0, 0, 0)
                    };
                    currentListStyle = listStyle;
                    document.Blocks.Add(currentList);
                }

                var item = new Paragraph { Margin = new Thickness(0, 2, 0, 2) };
                AddInlineContent(item.Inlines, unorderedMatch.Success
                    ? unorderedMatch.Groups[1].Value
                    : orderedMatch.Groups[1].Value);
                currentList.ListItems.Add(new ListItem(item));
                continue;
            }

            currentList = null;
            currentListStyle = null;
            var paragraph = new Paragraph { Margin = new Thickness(0, 0, 0, 10) };
            AddInlineContent(paragraph.Inlines, line);
            document.Blocks.Add(paragraph);
        }

        return document;
    }

    private static void AddInlineContent(InlineCollection inlines, string text)
    {
        var position = 0;
        foreach (Match match in InlinePattern.Matches(text))
        {
            if (match.Index > position)
            {
                inlines.Add(new Run(text[position..match.Index]));
            }

            if (match.Groups[1].Success)
            {
                inlines.Add(new Bold(new Run(match.Groups[1].Value)));
            }
            else if (match.Groups[2].Success)
            {
                inlines.Add(new Run(match.Groups[2].Value)
                {
                    FontFamily = new FontFamily("Consolas"),
                    Background = new SolidColorBrush(Color.FromRgb(240, 240, 240))
                });
            }
            else
            {
                inlines.Add(new Italic(new Run(match.Groups[3].Value)));
            }

            position = match.Index + match.Length;
        }

        if (position < text.Length)
        {
            inlines.Add(new Run(text[position..]));
        }
    }
}
