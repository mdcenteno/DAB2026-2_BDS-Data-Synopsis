using System.Collections.Generic;

namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed class TextFileOutput : IDisposable
    {
        private readonly StreamWriter writer;

        public string FilePath { get; }

        public TextFileOutput(string filePath)
            : this(filePath, append: false, addTimestamp: true)
        {
        }

        public TextFileOutput(string filePath, bool append, bool addTimestamp)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            FilePath = Path.GetFullPath(filePath);
            string? directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string actualFilePath = addTimestamp
                ? $"{FilePath}_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                : FilePath;

            writer = new StreamWriter(actualFilePath, append);
        }

        public void WriteLine(string value)
        {
            writer.WriteLine(value);
        }

        public void Write(string value)
        {
            writer.Write(value);
        }

        public void PrintHistogramBar(SortedDictionary<int, int> histogram)
        {
            Printer.PrintHistogramBar(histogram, writer);
        }

        public void Dispose()
        {
            writer.Dispose();
        }
    }
}
