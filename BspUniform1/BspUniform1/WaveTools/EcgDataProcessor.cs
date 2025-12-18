using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BspUniform1.bspFileFormat;

using System.IO;
using System.Text.Json; // Requires .NET Core 3.1+ or System.Text.Json NuGet package

namespace BspUniform1.WaveTools
{
    public class EcgDataProcessor
    {
        /// <summary>
        /// Processes all 12 leads: retrieves data, smooths it, calculates the derivative, 
        /// and exports the results to a JSON file named after the Patient.
        /// </summary>
        /// <param name="hyperQTest">The source object containing the ECG data and Patient Info.</param>
        /// <param name="outputDirectory">The FOLDER where the file should be saved (e.g. "C:\ECG_Data").</param>
        /// <param name="smoothWindowSize">The strength of smoothing (default is 5).</param>
        public void ExportDerivativesToJson(HyperQTest hyperQTest, string outputDirectory, int smoothWindowSize = 5)
        {
            // 1. Validate Data Source
            if (hyperQTest == null) throw new ArgumentNullException(nameof(hyperQTest));

            // 2. Generate Filename based on Patient Info
            // Accessing: PatientInfos.PatientInfo.FirstName + " " + UniqueId
            string firstName = hyperQTest.PatientInfos?.PatientInfo?.FirstName.val ?? "Unknown";
            string uniqueId = hyperQTest.PatientInfos?.PatientInfo?.UniqueId.val ?? "NoID";

            string fileName = $"{firstName} {uniqueId}.json";

            // Remove invalid characters from filename (e.g., if ID contains '/' or ':')
            string sanitizedFileName = SanitizeFileName(fileName);

            // Combine folder and filename
            string fullOutputPath = Path.Combine(outputDirectory, sanitizedFileName);

            // 3. Prepare Data Container
            var allLeadsData = new Dictionary<string, List<float>>();

            // 4. Iterate through every lead
            foreach (LeadName lead in Enum.GetValues(typeof(LeadName)))
            {
                List<float> rawData = hyperQTest.getCurve(lead);

                if (rawData == null || rawData.Count == 0) continue;

                // Smooth Data
                List<float> smoothedData = SmoothData(rawData, smoothWindowSize);

                // Calculate Derivative
                List<float> derivativeData = CalculateFirstDerivative(smoothedData);

                List<float> trimmedData = TrimTrailingZeros(derivativeData);

                allLeadsData.Add(lead.ToString(), trimmedData);
            }

            // 5. Serialize and Write to File
            try
            {
                Directory.CreateDirectory(outputDirectory);

                // CHANGE HERE: WriteIndented = false ensures the JSON is on one line
                var options = new JsonSerializerOptions { WriteIndented = false };

                string jsonString = JsonSerializer.Serialize(allLeadsData, options);

                File.WriteAllText(fullOutputPath, jsonString);

                Console.WriteLine($"Successfully exported to: {fullOutputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving JSON file: {ex.Message}");
            }
        }


        // --- Helper Methods ---

        /// <summary>
        /// Removes zeros from the end of the list.
        /// </summary>
        private List<float> TrimTrailingZeros(List<float> data)
        {
            if (data == null || data.Count == 0) return new List<float>();

            int lastIndex = data.Count - 1;

            // Traverse backwards until we find a non-zero value
            // Using a small epsilon for float comparison to catch "0.0"
            while (lastIndex >= 0 && Math.Abs(data[lastIndex]) < 0.000001f)
            {
                lastIndex--;
            }

            // If the whole array was zeros, return empty, otherwise return the slice
            if (lastIndex < 0) return new List<float>();

            // GetRange(index, count) -> index 0, count is lastIndex + 1
            return data.GetRange(0, lastIndex + 1);
        }

        /// <summary>
        /// Helper to remove characters that are not allowed in Windows/Linux filenames.
        /// </summary>
        private string SanitizeFileName(string name)
        {
            string invalidChars = new string(Path.GetInvalidFileNameChars());
            foreach (char c in invalidChars)
            {
                name = name.Replace(c.ToString(), "");
            }
            return name;
        }

        private List<float> SmoothData(List<float> data, int windowSize)
        {
            if (data == null || data.Count == 0) return new List<float>();

            List<float> smoothedResults = new List<float>(data.Count);
            int halfWindow = windowSize / 2;

            for (int i = 0; i < data.Count; i++)
            {
                float sum = 0;
                int count = 0;
                for (int j = i - halfWindow; j <= i + halfWindow; j++)
                {
                    if (j >= 0 && j < data.Count)
                    {
                        sum += data[j];
                        count++;
                    }
                }
                smoothedResults.Add(sum / count);
            }
            return smoothedResults;
        }

        private List<float> CalculateFirstDerivative(List<float> data, float samplingInterval = 1.0f)
        {
            if (data == null || data.Count < 2) return new List<float>();

            List<float> derivative = new List<float>(data.Count);

            // Forward difference
            derivative.Add((data[1] - data[0]) / samplingInterval);

            // Central difference
            for (int i = 1; i < data.Count - 1; i++)
            {
                float dy = (data[i + 1] - data[i - 1]) / 2.0f;
                derivative.Add(dy / samplingInterval);
            }

            // Backward difference
            derivative.Add((data[data.Count - 1] - data[data.Count - 2]) / samplingInterval);

            return derivative;
        }
    }
}
