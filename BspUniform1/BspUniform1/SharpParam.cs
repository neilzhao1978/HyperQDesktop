using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace BspUniform1
{
    public class SharpParam
    {
        public double ParamMaxSpanMinutes { get; set; }
        public double ParamMinCumDrop { get; set; }
        public double ParamAbsDrop { get; set; }
        public bool IsAnd { get; set; }

        private static readonly string FileName = "sharpParam.json";

        /// <summary>
        /// Save parameters to sharpParam.json in the current directory.
        /// </summary>
        public void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FileName, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving parameters: " + ex.Message);
            }
        }

        /// <summary>
        /// Load parameters from sharpParam.json in the current directory.
        /// If the file does not exist, returns default values.
        /// </summary>
        public static SharpParam Load()
        {
            try
            {
                if (File.Exists(FileName))
                {
                    string json = File.ReadAllText(FileName);
                    return JsonSerializer.Deserialize<SharpParam>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading parameters: " + ex.Message);
            }

            // Return default object if reading failed
            return new SharpParam();
        }
    }
}
