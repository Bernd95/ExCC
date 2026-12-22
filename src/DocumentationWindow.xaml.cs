using System.Windows;
using ExCC.Services;

namespace ExCC;

public partial class DocumentationWindow : Window
{
    public DocumentationWindow(string markdown)
    {
        InitializeComponent();
        DocumentViewer.Document = MarkdownDocumentRenderer.Render(markdown);
    }
}
