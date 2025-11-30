using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using TranslationLearner.Library;
using TranslationLearner.Library.Models;
using System.Linq;
using System;
using ExportFormat = TranslationLearner.Library.ExportFormat;

namespace TranslationLearner.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly TranslationProjectManager _projectManager;

        [ObservableProperty]
        private string _sourceFilePath = string.Empty;

        [ObservableProperty]
        private string _translationFilePath = string.Empty;

        [ObservableProperty]
        private ObservableCollection<TranslationPairViewModel> _translationPairs = new();

        [ObservableProperty]
        private TranslationPairViewModel? _selectedTranslationPair;

        [ObservableProperty]
        private bool _isProjectLoaded;

        [ObservableProperty]
        private string _projectName = "未命名项目";

        [ObservableProperty]
        private double _translationProgress;

        public MainWindowViewModel()
        {
            _projectManager = new TranslationProjectManager();
            UpdateProgress();
        }

        [RelayCommand]
        private async Task LoadSourceFileAsync()
        {
            var filePath = await FileDialogHelper.ShowOpenFileDialogAsync("选择原文文件", "文本文件|*.txt");
            if (!string.IsNullOrEmpty(filePath))
            {
                SourceFilePath = filePath;
                await LoadProjectAsync();
            }
        }

        [RelayCommand]
        private async Task LoadTranslationFileAsync()
        {
            var filePath = await FileDialogHelper.ShowOpenFileDialogAsync("选择翻译文件", "文本文件|*.txt");
            if (!string.IsNullOrEmpty(filePath))
            {
                TranslationFilePath = filePath;
                await LoadProjectAsync();
            }
        }

        [RelayCommand]
        private async Task CreateNewProjectAsync()
        {
            var sourcePath = await FileDialogHelper.ShowOpenFileDialogAsync("选择原文文件", "文本文件|*.txt");
            if (string.IsNullOrEmpty(sourcePath)) return;

            var savePath = await FileDialogHelper.ShowSaveFileDialogAsync("保存翻译项目", "翻译项目|*.tlp");
            if (string.IsNullOrEmpty(savePath)) return;

            var project = await _projectManager.CreateNewProjectAsync(sourcePath, savePath);
            await LoadProjectAsync(project);
        }

        [RelayCommand]
        private async Task SaveProjectAsync()
        {
            if (_projectManager.CurrentProject != null)
            {
                await _projectManager.SaveProjectAsync();
            }
        }

        [RelayCommand]
        private async Task ExportTranslationsAsync()
        {
            if (_projectManager.CurrentProject == null) return;

            var filePath = await FileDialogHelper.ShowSaveFileDialogAsync("导出翻译", "文本文件|*.txt");
            if (!string.IsNullOrEmpty(filePath))
            {
                await _projectManager.ExportTranslationsAsync(filePath, ExportFormat.Text);
            }
        }

        [RelayCommand]
        private async Task GenerateAITranslationAsync()
        {
            if (_projectManager.CurrentProject == null) return;

            foreach (var pair in TranslationPairs.Where(p => string.IsNullOrEmpty(p.Translation)))
            {
                // 模拟AI翻译 - 实际项目中可以集成真实的翻译API
                pair.Translation = await Task.Run(() => $"AI翻译: {pair.OriginalText}");
                pair.IsAITranslation = true;
            }

            UpdateProgress();
        }

        private async Task LoadProjectAsync(TranslationProject? project = null)
        {
            if (project == null && !string.IsNullOrEmpty(SourceFilePath))
            {
                project = await _projectManager.LoadProjectAsync(SourceFilePath, TranslationFilePath);
            }

            if (project != null)
            {
                TranslationPairs.Clear();
                foreach (var pair in project.TranslationPairs)
                {
                    TranslationPairs.Add(new TranslationPairViewModel(pair));
                }
                IsProjectLoaded = true;
                ProjectName = project.Name;
                UpdateProgress();
            }
        }

        private void UpdateProgress()
        {
            if (TranslationPairs.Count == 0)
            {
                TranslationProgress = 0;
                return;
            }

            var completedCount = TranslationPairs.Count(p => !string.IsNullOrEmpty(p.Translation));
            TranslationProgress = (double)completedCount / TranslationPairs.Count * 100;
        }

        partial void OnSelectedTranslationPairChanged(TranslationPairViewModel? value)
        {
            if (value != null)
            {
                value.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(TranslationPairViewModel.Translation))
                    {
                        UpdateProgress();
                        // 自动保存更改
                        _ = SaveProjectAsync();
                    }
                };
            }
        }
    }

    public partial class TranslationPairViewModel : ObservableObject
    {
        private readonly TranslationPair _translationPair;

        public TranslationPairViewModel(TranslationPair translationPair)
        {
            _translationPair = translationPair;
        }

        public string OriginalText => _translationPair.OriginalText;

        [ObservableProperty]
        private string _translation = string.Empty;

        partial void OnTranslationChanged(string value)
        {
            _translationPair.Translation = value;
        }

        [ObservableProperty]
        private bool _isAITranslation;
    }
}