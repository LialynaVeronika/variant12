
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.IO;

namespace variant12
{
    public partial class MainWindow : Window
    {
        private string ResultText = "Результат:";

        public MainWindow()
        {
            InitializeComponent();

            LoadSettings();
            ApplySettings();
        }

        // Расчет по выбранному пункту меню или кнопке панели
        private void Calculate_Click(object? sender, RoutedEventArgs e)
        {
            var surname = InputSurname.Text;
            var weight = InputWeight.Text;
            var height = InputHeight.Text;

            if (string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(weight) ||
                string.IsNullOrWhiteSpace(height))
            {
                ResultText = "Пожалуйста, заполните все поля.";
                ResultBlock.Text = ResultText;
                return;
            }

            if (!double.TryParse(weight, out double weightValue) ||
                weightValue <= 0)
            {
                ResultText = "Введите корректный вес!";
                ResultBlock.Text = ResultText;
                return;
            }

            if (!double.TryParse(height, out double heightValue) ||
                heightValue < 0.1 || heightValue > 2.7)
            {
                ResultText = "Введите корректный рост (от 0,1 до 2,7)!";
                ResultBlock.Text = ResultText;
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
            else
            {
                result = "Выберите расчет.";
            }

            if (CheckTargetRange.IsChecked == true)
            {
                result += $"\nЦелевой диапазон веса: {minWeight:F2} - {maxWeight:F2} кг.";
            }

            ResultText = result;
            ResultBlock.Text = ResultText;
        }

        // Скрытие панели инструментов
        private void CheckBox_IsCheckedChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox)
            {
                InstrumentalPanel.IsVisible = checkBox.IsChecked == false;
            }
        }

        // Сохранение результата
        private void SaveResult_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputSurname.Text) ||
                string.IsNullOrWhiteSpace(InputWeight.Text) ||
                string.IsNullOrWhiteSpace(InputHeight.Text))
            {
                ResultText = "Сначала заполните все поля!";
                ResultBlock.Text = ResultText;
                return;
            }

            if (ResultText.StartsWith("Введите") ||
                ResultText.StartsWith("Пожалуйста") ||
                ResultText == "Результат:" ||
                ResultText == "Выберите расчет.")
            {
                ResultText = "Исправьте ошибки перед сохранением или выберите расчет!";
                ResultBlock.Text = ResultText;
                return;
            }

            File.AppendAllText("results.txt",
                DateTime.Now + "\n" + ResultText + "\n\n");

            ResultText += "\n\nРезультат сохранён в файл!";
            ResultBlock.Text = ResultText;

            Close();
        }

        // Настройки окна
        private string currentColor = "White";
        private int currentWidth = 550;

        private async void MenuItem_Click(object? sender, RoutedEventArgs e)
        {
            var settings = new SettingsWindow(currentColor, currentWidth);

            await settings.ShowDialog(this);

            if (settings.IsApplied)
            {
                currentColor = settings.ColorValue;
                currentWidth = settings.WidthValue;

                ApplySettings();
                SaveSettings();
            }
        }

        private void ApplySettings()
        {
            Width = currentWidth;

            if (currentColor == "White")
                Background = Brushes.White;
            else if (currentColor == "Yellow")
                Background = Brushes.LightYellow;
            else if (currentColor == "LightBlue")
                Background = Brushes.LightBlue;
        }

        private void SaveSettings()
        {
            using var writer = new StreamWriter("settings.txt", false);

            writer.WriteLine(currentColor);
            writer.WriteLine(currentWidth);
        }

        private void LoadSettings()
        {
            if (File.Exists("settings.txt"))
            {
                string[] lines = File.ReadAllLines("settings.txt");

                if (lines.Length >= 2)
                {
                    if (lines[0] == "Yellow" ||
                        lines[0] == "White" ||
                        lines[0] == "LightBlue")
                    {
                        currentColor = lines[0];
                    }

                    if (int.TryParse(lines[1], out int width))
                    {
                        if (width == 550 || width == 700 || width == 850)
                            currentWidth = width;
                    }
                }
            }
        }
    }
}
