using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;

namespace TranslationLearner
{
    public static class FileDialogHelper
    {
        public static async Task<string?> ShowOpenFileDialogAsync(string title, string filter)
        {
            var dialog = new OpenFileDialog
            {
                Title = title,
                Filters = CreateFilters(filter)
            };

            var window = GetMainWindow();
            if (window != null)
            {
                var result = await dialog.ShowAsync(window);
                return result?[0];
            }
            return null;
        }

        public static async Task<string?> ShowSaveFileDialogAsync(string title, string filter)
        {
            var dialog = new SaveFileDialog
            {
                Title = title,
                Filters = CreateFilters(filter)
            };

            var window = GetMainWindow();
            if (window != null)
            {
                return await dialog.ShowAsync(window);
            }
            return null;
        }

        private static List<FileDialogFilter> CreateFilters(string filter)
        {
            var filters = new List<FileDialogFilter>();
            var filterParts = filter.Split('|');
            
            for (int i = 0; i < filterParts.Length; i += 2)
            {
                if (i + 1 < filterParts.Length)
                {
                    var extensions = filterParts[i + 1].Split(';');
                    filters.Add(new FileDialogFilter
                    {
                        Name = filterParts[i],
                        Extensions = extensions.Select(ext => ext.TrimStart('*').TrimStart('.')).ToList()
                    });
                }
            }
            
            return filters;
        }

        private static Window? GetMainWindow()
        {
            return App.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                ? desktop.MainWindow
                : null;
        }
    }
}