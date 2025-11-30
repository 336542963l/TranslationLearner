using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TranslationLearner.Library
{
    public static class TextSplitter
    {
        private static readonly Regex SentenceRegex = new(
            @"(?<=[。！？.!?])\s+", 
            RegexOptions.Compiled);

        public static List<string> SplitIntoSentences(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            var sentences = SentenceRegex.Split(text)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToList();

            return sentences.Count > 0 ? sentences : new List<string> { text.Trim() };
        }

        public static List<string> SplitIntoParagraphs(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            return text.Split(new[] { "\r\n\r\n", "\n\n", "\r\r" }, 
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();
        }
    }
}