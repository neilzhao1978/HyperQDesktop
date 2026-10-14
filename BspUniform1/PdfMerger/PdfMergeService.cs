using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfMerger
{
    internal static class PdfMergeService
    {
        public static void Merge(IReadOnlyList<string> sourceFiles, string outputFile)
        {
            if (sourceFiles == null)
            {
                throw new ArgumentNullException(nameof(sourceFiles));
            }

            if (sourceFiles.Count < 2)
            {
                throw new ArgumentException("At least two PDF files are required.", nameof(sourceFiles));
            }

            if (string.IsNullOrWhiteSpace(outputFile))
            {
                throw new ArgumentException("An output file is required.", nameof(outputFile));
            }

            string fullOutputPath = Path.GetFullPath(outputFile);
            if (sourceFiles.Any(path => string.Equals(
                Path.GetFullPath(path),
                fullOutputPath,
                StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("The output file cannot overwrite a selected source file.");
            }

            string? outputDirectory = Path.GetDirectoryName(fullOutputPath);
            if (string.IsNullOrWhiteSpace(outputDirectory))
            {
                throw new InvalidOperationException("The output directory is invalid.");
            }

            Directory.CreateDirectory(outputDirectory);
            string temporaryFile = Path.Combine(
                outputDirectory,
                "." + Guid.NewGuid().ToString("N") + ".tmp.pdf");

            try
            {
                using (var outputDocument = new PdfDocument())
                {
                    foreach (string sourceFile in sourceFiles)
                    {
                        using (PdfDocument inputDocument = PdfReader.Open(
                            sourceFile,
                            PdfDocumentOpenMode.Import))
                        {
                            for (int pageIndex = 0; pageIndex < inputDocument.PageCount; pageIndex++)
                            {
                                outputDocument.AddPage(inputDocument.Pages[pageIndex]);
                            }
                        }
                    }

                    outputDocument.Save(temporaryFile);
                }

                if (File.Exists(fullOutputPath))
                {
                    File.Replace(temporaryFile, fullOutputPath, null, true);
                }
                else
                {
                    File.Move(temporaryFile, fullOutputPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryFile))
                {
                    File.Delete(temporaryFile);
                }
            }
        }
    }
}
