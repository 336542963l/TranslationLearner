using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TranslationLearner.Library.Utilities
{
    public static class TextProcessor
    {
        public static List<string> SplitIntoSentences(string text)
        {
            var sentences = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
                return sentences;

            // 使用正则表达式分割句子
            var pattern = @"(?<=[.!?])\s+";
            var matches = Regex.Split(text, pattern);
            
            foreach (var sentence in matches)
            {
                if (!string.IsNullOrWhiteSpace(sentence))
                {
                    sentences.Add(sentence.Trim());
                }
            }
            
            return sentences;
        }

        public static string CleanText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;
                
            // 移除多余的空白字符
            return Regex.Replace(text, @"\s+", " ").Trim();
        }
    }
}