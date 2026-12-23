using System.Windows;

namespace ExCC;

public partial class InfoWindow : Window
{
    public InfoWindow(string infoText)
    {
        InitializeComponent();
        InfoTextBlock.Text = infoText;
    }
}
