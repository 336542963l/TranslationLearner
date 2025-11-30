using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TranslationLearner.Library.Models
{
    public class TranslationProject
    {
        public string Name { get; set; } = string.Empty;
        public string SourceFilePath { get; set; } = string.Empty;
        public string? TranslationFilePath { get; set; }
        public string ProjectFilePath { get; set; } = string.Empty;
        public List<TranslationPair> TranslationPairs { get; set; } = new();
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
    }

    public class TranslationPair
    {
        public string OriginalText { get; set; } = string.Empty;
        public string Translation { get; set; } = string.Empty;
        public bool IsAITranslation { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
    }
}