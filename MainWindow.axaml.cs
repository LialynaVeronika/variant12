using Avalonia.Controls;
using Avalonia.Interactivity;

namespace variant12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ButtonCalculate_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var surname = InputSurname.Text;
            var weight = InputWeight.Text;
            var height = InputHeight.Text;

            if (string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(weight) || string.IsNullOrWhiteSpace(height))
            {
                ResultText.Text = "Пожалуйста, заполните все поля.";
                return;
            }

            if (!double.TryParse(weight, out double weightValue) || weightValue <= 0)
            {
                ResultText.Text = "Введите корректный вес!";
                return;
            }

            if (!double.TryParse(height, out double heightValue) || heightValue < 0.1 || heightValue > 2.7)
            {
                ResultText.Text = "Введите корректный рост (от 0,1 до 2,7)!";
                return;
            }

            double bmi = weightValue / (heightValue * heightValue);

            string result = $"Студент: {surname}\n";

            if (RadioBMI.IsChecked == true)
            {
                result += $"Коэффициент массы тела: {bmi:F2}\n";

                if (bmi < 17)
                    result += "Обнаружен дефицит веса.";
                else
                    result += "Дефицит веса не обнаружен.";
            }

            else if (RadioDeficit.IsChecked == true)
            {
                double minWeight = 17 * heightValue * heightValue;
                double deficit = minWeight - weightValue;

                if (deficit > 0)
                    result += $"Недостающая масса: {deficit:F2} кг.";
                else
                    result += "Недостающая масса отсутствует.";
            }


            if (CheckTargetRange.IsChecked == true)
            {
                double minWeight = 17 * heightValue * heightValue;
                double maxWeight = 24.9 * heightValue * heightValue;

                result += $"\nЦелевой диапазон веса: {minWeight:F2} - {maxWeight:F2} кг.";
            }

            ResultText.Text = result;
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

            RadioBMI.IsChecked = true;
            RadioDeficit.IsChecked = false;
        }

        private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            RadioBMI.IsChecked = false;
            RadioDeficit.IsChecked = true;
        }

        private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            CheckTargetRange.IsChecked = !(CheckTargetRange.IsChecked == true);
        }

        private void CheckBox_IsCheckedChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox)
            {
                InstrumentalPanel.IsVisible = !(checkBox.IsChecked ?? false);
            }
        }
    }
}
