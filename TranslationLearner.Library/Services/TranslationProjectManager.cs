using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TranslationLearner.Library.Models;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TranslationLearner.Library
{
    public class TranslationProjectManager
    {
        public TranslationProject? CurrentProject { get; private set; }

        public async Task<TranslationProject> CreateNewProjectAsync(string sourceFilePath, string projectSavePath)
        {
            var sourceText = await File.ReadAllTextAsync(sourceFilePath, Encoding.UTF8);
            var sentences = TextSplitter.SplitIntoSentences(sourceText);

            var project = new TranslationProject
            {
                Name = Path.GetFileNameWithoutExtension(sourceFilePath),
                SourceFilePath = sourceFilePath,
                ProjectFilePath = projectSavePath,
                TranslationPairs = sentences.Select(s => new TranslationPair { OriginalText = s }).ToList()
            };

            CurrentProject = project;
            await SaveProjectAsync();
            return project;
        }

        public async Task<TranslationProject?> LoadProjectAsync(string sourceFilePath, string? translationFilePath = null)
        {
            // 首先尝试加载项目文件
            if (File.Exists(sourceFilePath) && Path.GetExtension(sourceFilePath).ToLower() == ".tlp")
            {
                return await LoadProjectFileAsync(sourceFilePath);
            }

            // 否则从原文和翻译文件创建项目
            var sourceText = await File.ReadAllTextAsync(sourceFilePath, Encoding.UTF8);
            var sourceSentences = TextSplitter.SplitIntoSentences(sourceText);

            List<string> translationSentences = new();
            if (!string.IsNullOrEmpty(translationFilePath) && File.Exists(translationFilePath))
            {
                var translationText = await File.ReadAllTextAsync(translationFilePath, Encoding.UTF8);
                translationSentences = TextSplitter.SplitIntoSentences(translationText);
            }

            var project = new TranslationProject
            {
                Name = Path.GetFileNameWithoutExtension(sourceFilePath),
                SourceFilePath = sourceFilePath,
                TranslationFilePath = translationFilePath,
                TranslationPairs = new List<TranslationPair>()
            };

            for (int i = 0; i < sourceSentences.Count; i++)
            {
                var translation = i < translationSentences.Count ? translationSentences[i] : string.Empty;
                project.TranslationPairs.Add(new TranslationPair
                {
                    OriginalText = sourceSentences[i],
                    Translation = translation
                });
            }

            CurrentProject = project;
            return project;
        }

        public async Task SaveProjectAsync()
        {
            if (CurrentProject == null) return;

            CurrentProject.ModifiedDate = DateTime.Now;
            var json = JsonSerializer.Serialize(CurrentProject, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(CurrentProject.ProjectFilePath, json, Encoding.UTF8);
        }

        public async Task ExportTranslationsAsync(string exportPath, ExportFormat format)
        {
            if (CurrentProject == null) return;

            var translations = CurrentProject.TranslationPairs
                .Where(p => !string.IsNullOrEmpty(p.Translation))
                .Select(p => p.Translation);

            switch (format)
            {
                case ExportFormat.Text:
                    await File.WriteAllTextAsync(exportPath, string.Join(Environment.NewLine + Environment.NewLine, translations), Encoding.UTF8);
                    break;
                case ExportFormat.Json:
                    var json = JsonSerializer.Serialize(CurrentProject.TranslationPairs, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    await File.WriteAllTextAsync(exportPath, json, Encoding.UTF8);
                    break;
            }
        }

        private async Task<TranslationProject?> LoadProjectFileAsync(string projectFilePath)
        {
            try
            {
                var json = await File.ReadAllTextAsync(projectFilePath, Encoding.UTF8);
                var project = JsonSerializer.Deserialize<TranslationProject>(json);
                CurrentProject = project;
                return project;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public enum ExportFormat
    {
        Text,
        Json
    }
}