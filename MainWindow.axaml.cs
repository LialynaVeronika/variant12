
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.ComponentModel;
using System.IO;

namespace variant12
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string resultText = "Результат:";

        public string ResultText
        {
            get => resultText;
            set
            {
                resultText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ResultText)));
            }
        }

        public new event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Input_TextChanged(object? sender, TextChangedEventArgs e)
        {
            var surname = InputSurname.Text;
            var weight = InputWeight.Text;
            var height = InputHeight.Text;

            if (string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(weight) ||
                string.IsNullOrWhiteSpace(height))
            {
                ResultText = "Пожалуйста, заполните все поля.";
                return;
            }

            if (!double.TryParse(weight, out double weightValue) || weightValue <= 0)
            {
                ResultText = "Введите корректный вес!";
                return;
            }

            if (!double.TryParse(height, out double heightValue) ||
                heightValue < 0.1 || heightValue > 2.7)
            {
                ResultText = "Введите корректный рост (от 0,1 до 2,7)!";
                return;
            }

            double bmi = weightValue / (heightValue * heightValue);
            double minWeight = 17 * heightValue * heightValue;
            double deficit = minWeight - weightValue;
            double maxWeight = 24.9 * heightValue * heightValue;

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
                if (deficit > 0)
                    result += $"Недостающая масса: {deficit:F2} кг.";
                else
                    result += "Недостающая масса отсутствует.";
            }

            if (CheckTargetRange.IsChecked == true)
            {
                result += $"\nЦелевой диапазон веса: {minWeight:F2} - {maxWeight:F2} кг.";
            }

            ResultText = result;
        }

        private void Button_Click(object? sender, RoutedEventArgs e)
        {
            RadioBMI.IsChecked = true;
            RadioDeficit.IsChecked = false;
            Button2.IsChecked = false;

            Calculate();
        }

        private void Button_Click_1(object? sender, RoutedEventArgs e)
        {
            RadioBMI.IsChecked = false;
            RadioDeficit.IsChecked = true;
            Button1.IsChecked = false;

            Calculate();
        }

        private void Button_Click_2(object? sender, RoutedEventArgs e)
        {
            CheckTargetRange.IsChecked = !(CheckTargetRange.IsChecked == true);

            Calculate();
        }

        private void CheckBox_IsCheckedChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox)
            {
                InstrumentalPanel.IsVisible = (checkBox.IsChecked == false);
            }
        }

        private void RadioBMI_Click(object? sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            Input_TextChanged(null, null!);
        }

        private void SaveResult_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputSurname.Text) || string.IsNullOrWhiteSpace(InputWeight.Text) || string.IsNullOrWhiteSpace(InputHeight.Text))
            {
                ResultText = "Сначала заполните все поля!";
                return;
            }

            if (ResultText.StartsWith("Введите") || ResultText.StartsWith("Пожалуйста"))
            {
                ResultText = "Исправьте ошибки перед сохранением!";
                return;
            }

            File.AppendAllText("results.txt",
                DateTime.Now + "\n" + ResultText + "\n\n");

            ResultText += "\n\nРезультат сохранён в файл!";
        }
    }
}
