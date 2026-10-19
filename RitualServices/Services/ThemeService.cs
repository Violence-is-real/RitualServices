using System;
using System.IO;
using System.Windows;

namespace RitualServices.Services
{
    public static class ThemeService
    {
        private const string LightPath = "Themes/LightTheme.xaml";
        private const string DarkPath = "Themes/DarkTheme.xaml";

        public static void Apply(string theme)
        {
            var dict = new ResourceDictionary
            {
                Source = new Uri(theme == "Dark" ? DarkPath : LightPath, UriKind.Relative)
            };

            var merged = Application.Current.Resources.MergedDictionaries;
            if (merged.Count == 0) merged.Add(dict);
            else merged[0] = dict;

            // Сохраняем выбор пользователя между запусками
            File.WriteAllText("theme.txt", theme);
        }

        public static string LoadSaved()
        {
            return File.Exists("theme.txt") ? File.ReadAllText("theme.txt").Trim() : "Light";
        }
    }
}