namespace TranslationLearner.Library.Models
{
    public enum ExportFormat
    {
        Text,
        Word,
        PDF,
        Excel
    }

    public static class ExportFormatExtensions
    {
        public static string GetDisplayName(this ExportFormat format)
        {
            return format switch
            {
                ExportFormat.Text => "文本文件 (.txt)",
                ExportFormat.Word => "Word文档 (.docx)",
                ExportFormat.PDF => "PDF文件 (.pdf)",
                ExportFormat.Excel => "Excel文件 (.xlsx)",
                _ => format.ToString()
            };
        }

        public static string GetFileExtension(this ExportFormat format)
        {
            return format switch
            {
                ExportFormat.Text => ".txt",
                ExportFormat.Word => ".docx",
                ExportFormat.PDF => ".pdf",
                ExportFormat.Excel => ".xlsx",
                _ => ".txt"
            };
        }

        public static string GetFileFilter(this ExportFormat format)
        {
            return format switch
            {
                ExportFormat.Text => "文本文件|*.txt",
                ExportFormat.Word => "Word文档|*.docx",
                ExportFormat.PDF => "PDF文件|*.pdf",
                ExportFormat.Excel => "Excel文件|*.xlsx",
                _ => "所有文件|*.*"
            };
        }
    }
}