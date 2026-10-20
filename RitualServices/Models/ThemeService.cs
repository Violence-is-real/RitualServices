using System;
using System.IO;
using System.Windows;

namespace RitualServices.Models
{
    public static class ThemeService
    {
        // Указываем корректный путь к вашим словарям стилей (папка Styles, как обсуждалось ранее)
        private const string LightPath = "Themes/LightTheme.xaml";
        private const string DarkPath = "Themes/DarkTheme.xaml";

        public static void Apply(string theme)
        {
            try
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri(theme == "Dark" ? DarkPath : LightPath, UriKind.Relative)
                };

                var merged = Application.Current.Resources.MergedDictionaries;
                if (merged.Count > 1)
                    merged[1] = dict;
                else
                    merged.Add(dict);

                File.WriteAllText("theme.txt", theme);

                // Принудительно обновляем фон для всех открытых окон прямо сейчас
                foreach (Window window in Application.Current.Windows)
                {
                    window.SetResourceReference(Window.BackgroundProperty, "BackgroundBrush");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying theme: " + ex.Message);
            }
        }

        public static string LoadSaved()
        {
            return File.Exists("theme.txt") ? File.ReadAllText("theme.txt").Trim() : "Dark"; // По умолчанию пусть будет Dark, раз у вас темный стиль основной
        }
    }
}