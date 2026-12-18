
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace variant12
{
    public partial class SettingsWindow : Window
    {
        public string ColorValue { get; set; } = "White";

        public int WidthValue { get; set; } = 700;

        public bool IsApplied { get; private set; }

        public SettingsWindow()
        {
            InitializeComponent();
        }

        public SettingsWindow(string color, int width) : this()
        {
            ColorValue = color;
            WidthValue = width;

            RadioWhite.IsChecked = color == "White";
            RadioYellow.IsChecked = color == "Yellow";
            RadioLightBlue.IsChecked = color == "LightBlue";

            RadioSmall.IsChecked = width == 550;
            RadioMedium.IsChecked = width == 700;
            RadioLarge.IsChecked = width == 850;
        }

        private void Button_Click(object? sender, RoutedEventArgs e)
        {
            if (RadioWhite.IsChecked == true)
                ColorValue = "White";
            else if (RadioYellow.IsChecked == true)
                ColorValue = "Yellow";
            else if (RadioLightBlue.IsChecked == true)
                ColorValue = "LightBlue";

            if (RadioSmall.IsChecked == true)
                WidthValue = 550;
            else if (RadioMedium.IsChecked == true)
                WidthValue = 700;
            else if (RadioLarge.IsChecked == true)
                WidthValue = 850;

            IsApplied = true;

            Close();
        }

        private void Button_Click_1(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
