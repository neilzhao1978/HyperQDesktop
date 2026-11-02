using System;

namespace PdfMerger
{
    internal sealed class PdfFileItem
    {
        public bool Selected { get; set; }

        public string FileName { get; set; } = string.Empty;

        public DateTime CreationTime { get; set; }

        public string Size { get; set; } = string.Empty;

        public string FullPath { get; set; } = string.Empty;
    }
}
