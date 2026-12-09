using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    public class AppSettingsService
    {
        private const string ThemeKey =
            "AppTheme";

        public string Theme =>
            Preferences.Default.Get(
                ThemeKey,
                "Light");

        public void SetTheme(string theme)
        {
            Preferences.Default.Set(
                ThemeKey,
                theme);
        }
    }
}
