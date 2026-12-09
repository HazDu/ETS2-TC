using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ETS2_TC;

/// Interaction logic for MainWindow.xaml
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsAsciiDigit);
    }
    private void NumberOnly_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space)
            e.Handled = true;
    }
    private void NumberOnly_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(typeof(string)) is string text && text.All(char.IsAsciiDigit))
            return;            // pasted text is only digits, so allow it

        e.CancelCommand();     // block anything else
    }

    private void ConvertButton_Click(object sender, RoutedEventArgs e)
    {
        HoursBox.Text = string.IsNullOrWhiteSpace(HoursBox.Text) ? "0" : HoursBox.Text;
        MinutesBox.Text = string.IsNullOrWhiteSpace(MinutesBox.Text) ? "0" : MinutesBox.Text;
        
        if (!int.TryParse(HoursBox.Text, out var hoursBox) || !int.TryParse(MinutesBox.Text, out var minutesBox))
        {
            ResultText.Text = "Please enter whole numbers only.";
            return;
        }
        
        double hours = hoursBox;
        double minutes = minutesBox;
        double totalMinutes = 0;

        if (EtsToRealRadio.IsChecked == true)
        {
            totalMinutes = (minutes + (60 * hours)) / 19;
            hours= Math.Floor(totalMinutes / 60);
            minutes = Math.Round(totalMinutes % 60);
            ResultText.Text = $"That's {hours} hours and {minutes} minutes in real time.";
        }
        else
        {
            totalMinutes = (minutes + (60 * hours)) * 19;
            hours= Math.Floor(totalMinutes / 60);
            minutes = Math.Round(totalMinutes % 60);
            ResultText.Text = $"That's {hours} hours and {minutes} minutes in Euro truck Simulator 2.";
        }
    }
}