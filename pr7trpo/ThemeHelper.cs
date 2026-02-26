using System;
using System.Windows;

namespace pr7trpo
{
    static class ThemeHelper
    {
        public static void ApplyLightTheme()
        {
            try
            {
                var app = Application.Current;
                var resources = app.Resources;

                var lightTheme = new ResourceDictionary();
                lightTheme.Source = new Uri("Colors.xaml", UriKind.Relative);

                bool found = false;

                for (int i = 0; i < resources.MergedDictionaries.Count; i++)
                {
                    var dict = resources.MergedDictionaries[i];
                    if (dict.Source != null)
                    {
                        string name = dict.Source.OriginalString.ToLower();
                        if (name.Contains("colors.xaml") || name.Contains("darktheme.xaml"))
                        {
                            resources.MergedDictionaries[i] = lightTheme;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    resources.MergedDictionaries.Insert(1, lightTheme);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке светлой темы: " + ex.Message);
            }
        }

        public static void ApplyDarkTheme()
        {
            try
            {
                var app = Application.Current;
                var resources = app.Resources;

                var darkTheme = new ResourceDictionary();
                darkTheme.Source = new Uri("DarkTheme.xaml", UriKind.Relative);

                bool found = false;

                for (int i = 0; i < resources.MergedDictionaries.Count; i++)
                {
                    var dict = resources.MergedDictionaries[i];
                    if (dict.Source != null)
                    {
                        string name = dict.Source.OriginalString.ToLower();
                        if (name.Contains("colors.xaml") || name.Contains("darktheme.xaml"))
                        {
                            resources.MergedDictionaries[i] = darkTheme;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    resources.MergedDictionaries.Insert(1, darkTheme);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке темной темы: " + ex.Message);
            }
        }
    }
}